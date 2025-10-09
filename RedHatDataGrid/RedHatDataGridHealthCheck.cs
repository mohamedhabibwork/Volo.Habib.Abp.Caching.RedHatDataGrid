using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Health check for Red Hat Data Grid connectivity
/// </summary>
public class RedHatDataGridHealthCheck : IHealthCheck
{
    private readonly IRedHatDataGridCacheClient _cacheClient;
    private readonly RedHatDataGridOptions _options;
    private readonly ILogger<RedHatDataGridHealthCheck> _logger;

    /// <summary>
    /// Initializes a new instance of the RedHatDataGridHealthCheck class
    /// </summary>
    /// <param name="cacheClient">The Red Hat Data Grid cache client</param>
    /// <param name="options">Configuration options</param>
    /// <param name="logger">Logger instance</param>
    public RedHatDataGridHealthCheck(
        IRedHatDataGridCacheClient cacheClient,
        IOptions<RedHatDataGridOptions> options,
        ILogger<RedHatDataGridHealthCheck> logger)
    {
        _cacheClient = cacheClient;
        _options = options.Value;
        _logger = logger;
    }

    /// <summary>
    /// Performs a health check on the Red Hat Data Grid connection
    /// </summary>
    /// <param name="context">The health check context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Health check result</returns>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var timeoutCts = new CancellationTokenSource(
                TimeSpan.FromSeconds(_options.HealthCheckTimeoutSeconds));
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
                cancellationToken, timeoutCts.Token);

            var isHealthy = await _cacheClient.HealthCheckAsync(linkedCts.Token);

            if (isHealthy)
            {
                var data = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["baseUrl"] = _options.BaseUrl,
                    ["defaultCache"] = _options.DefaultCacheName,
                    ["autoCreateCache"] = _options.AutoCreateCache
                };

                // Try to get cache size if possible
                try
                {
                    var cacheSize = await _cacheClient.GetCacheSizeAsync(
                        _options.DefaultCacheName, 
                        linkedCts.Token);
                    data["cacheSize"] = cacheSize;
                }
                catch
                {
                    // Ignore errors when getting cache size during health check
                }

                return HealthCheckResult.Healthy(
                    "Red Hat Data Grid is healthy",
                    data);
            }

            return HealthCheckResult.Unhealthy(
                "Red Hat Data Grid health check failed");
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Red Hat Data Grid health check timed out");
            return HealthCheckResult.Unhealthy(
                "Red Hat Data Grid health check timed out");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Red Hat Data Grid health check failed with exception");
            return HealthCheckResult.Unhealthy(
                "Red Hat Data Grid health check failed",
                ex);
        }
    }
}

