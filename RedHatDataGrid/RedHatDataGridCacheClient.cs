using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Red Hat Data Grid cache client implementation using REST API v2
/// Based on: https://docs.redhat.com/en/documentation/red_hat_data_grid/8.0/html/data_grid_rest_api/rest_v2_api
/// </summary>
public class RedHatDataGridCacheClient : IRedHatDataGridCacheClient, ITransientDependency
{
    private readonly HttpClient _httpClient;
    private readonly RedHatDataGridOptions _options;
    private readonly ILogger<RedHatDataGridCacheClient> _logger;
    private const string RestApiPrefix = "/rest/v2/caches";

    /// <summary>
    /// Initializes a new instance of the RedHatDataGridCacheClient class
    /// </summary>
    /// <param name="httpClientFactory">The HTTP client factory</param>
    /// <param name="options">Configuration options</param>
    /// <param name="logger">Logger instance</param>
    public RedHatDataGridCacheClient(
        IHttpClientFactory httpClientFactory,
        IOptions<RedHatDataGridOptions> options,
        ILogger<RedHatDataGridCacheClient> logger)
    {
        _httpClient = httpClientFactory.CreateClient(AbpRedHatDataGridModule.CacheHttpClientName);
        _options = options.Value;
        _logger = logger;

        ConfigureHttpClient();
    }

    private void ConfigureHttpClient()
    {
        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_options.RequestTimeoutSeconds);
        
        // Authentication is handled by HttpClientHandler in the module configuration
    }

    /// <summary>
    /// Gets a cache entry by key
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="key">The cache key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The cached value or null if not found</returns>
    public async Task<byte[]?> GetAsync(string cacheName, string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}/{Uri.EscapeDataString(key)}";
            
            _logger.LogDebug("Getting cache entry: {CacheName}/{Key}", cacheName, key);

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache entry: {CacheName}/{Key}", cacheName, key);
            throw;
        }
    }

    /// <summary>
    /// Sets a cache entry
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="key">The cache key</param>
    /// <param name="value">The value to cache</param>
    /// <param name="timeToLive">Optional time-to-live for the entry</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task SetAsync(
        string cacheName, 
        string key, 
        byte[] value, 
        TimeSpan? timeToLive = null, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Ensure cache exists
            if (_options.AutoCreateCache && !await CacheExistsAsync(cacheName, cancellationToken))
            {
                await CreateCacheAsync(cacheName, _options.CacheTemplate, cancellationToken);
            }

            var url = $"{RestApiPrefix}/{cacheName}/{Uri.EscapeDataString(key)}";

            using var content = new ByteArrayContent(value);
            content.Headers.ContentType = new MediaTypeHeaderValue(_options.ContentType);

            // Add TTL header if specified
            if (timeToLive.HasValue)
            {
                content.Headers.Add("timeToLiveSeconds", ((int)timeToLive.Value.TotalSeconds).ToString());
            }

            _logger.LogDebug("Setting cache entry: {CacheName}/{Key} ({Size} bytes)", 
                cacheName, key, value.Length);

            var response = await _httpClient.PutAsync(url, content, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache entry: {CacheName}/{Key}", cacheName, key);
            throw;
        }
    }

    /// <summary>
    /// Removes a cache entry
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="key">The cache key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the entry was removed, false if not found</returns>
    public async Task<bool> RemoveAsync(string cacheName, string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}/{Uri.EscapeDataString(key)}";
            
            _logger.LogDebug("Removing cache entry: {CacheName}/{Key}", cacheName, key);

            var response = await _httpClient.DeleteAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache entry: {CacheName}/{Key}", cacheName, key);
            throw;
        }
    }

    /// <summary>
    /// Checks if a cache entry exists
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="key">The cache key</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the entry exists, false otherwise</returns>
    public async Task<bool> ExistsAsync(string cacheName, string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}/{Uri.EscapeDataString(key)}";
            
            var response = await _httpClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Head, url), 
                cancellationToken);

            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache entry existence: {CacheName}/{Key}", cacheName, key);
            return false;
        }
    }

    /// <summary>
    /// Creates a new cache
    /// </summary>
    /// <param name="cacheName">The name of the cache to create</param>
    /// <param name="templateName">Optional template name for cache configuration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the cache was created successfully</returns>
    public async Task<bool> CreateCacheAsync(
        string cacheName, 
        string? templateName = null, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            // First check if cache already exists
            var exists = await CacheExistsAsync(cacheName, cancellationToken);
            if (exists)
            {
                _logger.LogDebug("Cache already exists: {CacheName}", cacheName);
                return true;
            }

            var url = $"{RestApiPrefix}/{cacheName}";
            
            // Create cache configuration
            var cacheConfig = new
            {
                local_cache = new
                {
                    // Basic local cache configuration
                    statistics = true,
                    encoding = new
                    {
                        key = new { media_type = "application/x-java-object;type=java.lang.String" },
                        value = new { media_type = "application/x-java-object;type=java.lang.String" }
                    }
                }
            };

            var jsonContent = JsonSerializer.Serialize(cacheConfig);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            _logger.LogInformation("Creating cache: {CacheName} with template: {Template}", 
                cacheName, templateName ?? "default");

            var response = await _httpClient.PostAsync(url, content, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Conflict)
            {
                _logger.LogDebug("Cache already exists: {CacheName}", cacheName);
                return true;
            }

            if (response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK)
            {
                _logger.LogInformation("Cache created successfully: {CacheName}", cacheName);
                return true;
            }

            // Log the response for debugging
            var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogWarning("Unexpected response when creating cache {CacheName}: {StatusCode} - {Content}", 
                cacheName, response.StatusCode, responseContent);

            response.EnsureSuccessStatusCode();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating cache: {CacheName}", cacheName);
            return false;
        }
    }

    /// <summary>
    /// Checks if a cache exists
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if the cache exists, false otherwise</returns>
    public async Task<bool> CacheExistsAsync(string cacheName, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}";
            
            var response = await _httpClient.SendAsync(
                new HttpRequestMessage(HttpMethod.Head, url), 
                cancellationToken);

            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking cache existence: {CacheName}", cacheName);
            return false;
        }
    }

    /// <summary>
    /// Clears all entries from a cache
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public async Task ClearCacheAsync(string cacheName, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}?action=clear";
            
            _logger.LogInformation("Clearing cache: {CacheName}", cacheName);

            var response = await _httpClient.PostAsync(url, null, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing cache: {CacheName}", cacheName);
            throw;
        }
    }

    /// <summary>
    /// Gets cache size (number of entries)
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The number of entries in the cache</returns>
    public async Task<long> GetCacheSizeAsync(string cacheName, CancellationToken cancellationToken = default)
    {
        try
        {
            
            var url = $"{RestApiPrefix}/{cacheName}?action=size";
            
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var sizeString = await response.Content.ReadAsStringAsync(cancellationToken);
            return long.TryParse(sizeString, out var size) ? size : 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache size: {CacheName}", cacheName);
            return 0;
        }
    }

    /// <summary>
    /// Gets cache statistics
    /// </summary>
    /// <param name="cacheName">The name of the cache</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Cache statistics as JSON string</returns>
    public async Task<string?> GetCacheStatisticsAsync(string cacheName, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{RestApiPrefix}/{cacheName}?action=stats";
            
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache statistics: {CacheName}", cacheName);
            return null;
        }
    }

    /// <summary>
    /// Health check - verifies connectivity to Data Grid
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if Data Grid is accessible, false otherwise</returns>
    public async Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var url = "/rest/v2/server";
            
            var response = await _httpClient.GetAsync(url, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Red Hat Data Grid health check failed");
            return false;
        }
    }
}

