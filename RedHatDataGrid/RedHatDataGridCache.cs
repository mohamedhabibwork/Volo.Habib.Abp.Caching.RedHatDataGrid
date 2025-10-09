using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// IDistributedCache implementation for Red Hat Data Grid
/// This allows seamless integration with ABP Framework's caching system
/// </summary>
public class RedHatDataGridCache : IDistributedCache, ISingletonDependency
{
    private readonly IRedHatDataGridCacheClient _cacheClient;
    private readonly RedHatDataGridOptions _options;
    private readonly ILogger<RedHatDataGridCache> _logger;

    /// <summary>
    /// Initializes a new instance of the RedHatDataGridCache class
    /// </summary>
    /// <param name="cacheClient">The Red Hat Data Grid cache client</param>
    /// <param name="options">Configuration options</param>
    /// <param name="logger">Logger instance</param>
    public RedHatDataGridCache(
        IRedHatDataGridCacheClient cacheClient,
        IOptions<RedHatDataGridOptions> options,
        ILogger<RedHatDataGridCache> logger)
    {
        _cacheClient = cacheClient;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Gets a value with the given key
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <returns>The located value or null</returns>
    public byte[]? Get(string key)
    {
        return GetAsync(key).ConfigureAwait(false).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Gets a value with the given key asynchronously
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <param name="token">Optional. The CancellationToken to use</param>
    /// <returns>The located value or null</returns>
    public async Task<byte[]?> GetAsync(string key, CancellationToken token = default)
    {
        try
        {
            return await _cacheClient.GetAsync(_options.DefaultCacheName, key, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting cache key: {Key}", key);
            return null;
        }
    }

    /// <summary>
    /// Sets a value with the given key
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <param name="value">The value to set in the cache</param>
    /// <param name="options">The cache options for the entry</param>
    public void Set(string key, byte[] value, DistributedCacheEntryOptions options)
    {
        SetAsync(key, value, options).ConfigureAwait(false).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Sets a value with the given key asynchronously
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <param name="value">The value to set in the cache</param>
    /// <param name="options">The cache options for the entry</param>
    /// <param name="token">Optional. The CancellationToken to use</param>
    public async Task SetAsync(
        string key, 
        byte[] value, 
        DistributedCacheEntryOptions options, 
        CancellationToken token = default)
    {
        try
        {
            var timeToLive = GetTimeToLive(options);
            await _cacheClient.SetAsync(_options.DefaultCacheName, key, value, timeToLive, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting cache key: {Key}", key);
            throw;
        }
    }

    /// <summary>
    /// Refreshes a value in the cache based on its key, resetting its sliding expiration timeout (if any)
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    public void Refresh(string key)
    {
        RefreshAsync(key).ConfigureAwait(false).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Refreshes a value in the cache based on its key asynchronously, resetting its sliding expiration timeout (if any)
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <param name="token">Optional. The CancellationToken to use</param>
    public async Task RefreshAsync(string key, CancellationToken token = default)
    {
        try
        {
            // For sliding expiration support, we need to get and re-set the value
            var value = await _cacheClient.GetAsync(_options.DefaultCacheName, key, token);
            
            if (value != null)
            {
                var options = new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromSeconds(_options.DefaultSlidingExpirationSeconds)
                };
                
                var timeToLive = GetTimeToLive(options);
                await _cacheClient.SetAsync(_options.DefaultCacheName, key, value, timeToLive, token);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error refreshing cache key: {Key}", key);
        }
    }

    /// <summary>
    /// Removes the value with the given key
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    public void Remove(string key)
    {
        RemoveAsync(key).ConfigureAwait(false).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Removes the value with the given key asynchronously
    /// </summary>
    /// <param name="key">A string identifying the requested value</param>
    /// <param name="token">Optional. The CancellationToken to use</param>
    public async Task RemoveAsync(string key, CancellationToken token = default)
    {
        try
        {
            await _cacheClient.RemoveAsync(_options.DefaultCacheName, key, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing cache key: {Key}", key);
            throw;
        }
    }

    /// <summary>
    /// Calculates the time-to-live based on cache entry options
    /// </summary>
    private TimeSpan? GetTimeToLive(DistributedCacheEntryOptions options)
    {
        if (options.AbsoluteExpiration.HasValue)
        {
            return options.AbsoluteExpiration.Value - DateTimeOffset.UtcNow;
        }

        if (options.AbsoluteExpirationRelativeToNow.HasValue)
        {
            return options.AbsoluteExpirationRelativeToNow.Value;
        }

        if (options.SlidingExpiration.HasValue)
        {
            return options.SlidingExpiration.Value;
        }

        // Use default TTL from options
        return TimeSpan.FromSeconds(_options.DefaultAbsoluteExpirationSeconds);
    }
}

