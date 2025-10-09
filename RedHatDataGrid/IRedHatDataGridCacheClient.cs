using System;
using System.Threading;
using System.Threading.Tasks;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Interface for Red Hat Data Grid cache operations
/// </summary>
public interface IRedHatDataGridCacheClient
{
    /// <summary>
    /// Gets a cache entry by key
    /// </summary>
    Task<byte[]?> GetAsync(string cacheName, string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets a cache entry
    /// </summary>
    Task SetAsync(string cacheName, string key, byte[] value, TimeSpan? timeToLive = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a cache entry
    /// </summary>
    Task<bool> RemoveAsync(string cacheName, string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a cache entry exists
    /// </summary>
    Task<bool> ExistsAsync(string cacheName, string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new cache
    /// </summary>
    Task<bool> CreateCacheAsync(string cacheName, string? templateName = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a cache exists
    /// </summary>
    Task<bool> CacheExistsAsync(string cacheName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all entries from a cache
    /// </summary>
    Task ClearCacheAsync(string cacheName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets cache size (number of entries)
    /// </summary>
    Task<long> GetCacheSizeAsync(string cacheName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets cache statistics
    /// </summary>
    Task<string?> GetCacheStatisticsAsync(string cacheName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Health check - verifies connectivity to Data Grid
    /// </summary>
    Task<bool> HealthCheckAsync(CancellationToken cancellationToken = default);
}

