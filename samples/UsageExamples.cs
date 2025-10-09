using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Volo.Abp.Caching;
using Volo.Habib.Abp.Caching.RedHatDataGrid;
using Volo.Abp.DependencyInjection;

namespace Samples;

/// <summary>
/// Comprehensive usage examples for ABP Red Hat Data Grid Caching Module
/// </summary>
public class UsageExamples
{
    // ==================== EXAMPLE 1: Basic String Caching ====================
    
    public class BasicCachingExample : ITransientDependency
    {
        private readonly IDistributedCache _cache;

        public BasicCachingExample(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<string> GetUserNameAsync(int userId)
        {
            var key = $"user:{userId}:name";
            
            // Try to get from cache
            var cachedName = await _cache.GetStringAsync(key);
            if (cachedName != null)
            {
                return cachedName;
            }

            // Load from database
            var name = await LoadFromDatabaseAsync(userId);

            // Store in cache
            await _cache.SetStringAsync(
                key,
                name,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                }
            );

            return name;
        }

        private async Task<string> LoadFromDatabaseAsync(int userId)
        {
            // Simulate database call
            await Task.Delay(100);
            return $"User {userId}";
        }
    }

    // ==================== EXAMPLE 2: Type-Safe Caching ====================

    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class TypeSafeCachingExample : ITransientDependency
    {
        private readonly IDistributedCache<User> _userCache;

        public TypeSafeCachingExample(IDistributedCache<User> userCache)
        {
            _userCache = userCache;
        }

        public async Task<User> GetUserAsync(Guid userId)
        {
            // Automatic serialization/deserialization
            return await _userCache.GetOrAddAsync(
                userId.ToString(),
                async () => await LoadUserFromDatabaseAsync(userId),
                () => new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(15)
                }
            );
        }

        public async Task UpdateUserCacheAsync(User user)
        {
            await _userCache.SetAsync(
                user.Id.ToString(),
                user,
                new DistributedCacheEntryOptions
                {
                    SlidingExpiration = TimeSpan.FromMinutes(15)
                }
            );
        }

        public async Task InvalidateUserAsync(Guid userId)
        {
            await _userCache.RemoveAsync(userId.ToString());
        }

        private async Task<User> LoadUserFromDatabaseAsync(Guid userId)
        {
            await Task.Delay(100);
            return new User
            {
                Id = userId,
                Name = "John Doe",
                Email = "john@example.com",
                CreatedDate = DateTime.UtcNow
            };
        }
    }

    // ==================== EXAMPLE 3: Multiple Cache Names ====================

    public class MultiCacheExample : ITransientDependency
    {
        private readonly IRedHatDataGridCacheClient _cacheClient;

        public MultiCacheExample(IRedHatDataGridCacheClient cacheClient)
        {
            _cacheClient = cacheClient;
        }

        public async Task WorkWithMultipleCachesAsync()
        {
            // Use different caches for different data types
            var userData = System.Text.Encoding.UTF8.GetBytes("user data");
            var productData = System.Text.Encoding.UTF8.GetBytes("product data");

            await _cacheClient.SetAsync("users-cache", "user:1", userData);
            await _cacheClient.SetAsync("products-cache", "product:1", productData);

            // Get from specific cache
            var cachedUser = await _cacheClient.GetAsync("users-cache", "user:1");
            var cachedProduct = await _cacheClient.GetAsync("products-cache", "product:1");
        }

        public async Task<long> GetCacheSizeAsync(string cacheName)
        {
            return await _cacheClient.GetCacheSizeAsync(cacheName);
        }

        public async Task ClearSpecificCacheAsync(string cacheName)
        {
            await _cacheClient.ClearCacheAsync(cacheName);
        }
    }

    // ==================== EXAMPLE 4: Cache with Custom Key ====================

    public class CustomKeyCachingExample : ITransientDependency
    {
        private readonly IDistributedCache<User, string> _cache;

        public CustomKeyCachingExample(IDistributedCache<User, string> cache)
        {
            _cache = cache;
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _cache.GetOrAddAsync(
                email,
                async () => await FindUserByEmailAsync(email),
                () => new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                }
            );
        }

        private async Task<User> FindUserByEmailAsync(string email)
        {
            await Task.Delay(100);
            return new User { Email = email };
        }
    }

    // ==================== EXAMPLE 5: Cache Monitoring ====================

    public class CacheMonitoringExample : ITransientDependency
    {
        private readonly IRedHatDataGridCacheClient _cacheClient;
        private readonly Microsoft.Extensions.Logging.ILogger<CacheMonitoringExample> _logger;

        public CacheMonitoringExample(
            IRedHatDataGridCacheClient cacheClient,
            Microsoft.Extensions.Logging.ILogger<CacheMonitoringExample> logger)
        {
            _cacheClient = cacheClient;
            _logger = logger;
        }

        public async Task MonitorCacheHealthAsync()
        {
            // Health check
            var isHealthy = await _cacheClient.HealthCheckAsync();
            _logger.LogInformation("Data Grid Health: {Health}", isHealthy ? "Healthy" : "Unhealthy");

            // Get statistics
            var stats = await _cacheClient.GetCacheStatisticsAsync("my-cache");
            _logger.LogInformation("Cache Statistics: {Stats}", stats);

            // Get cache size
            var size = await _cacheClient.GetCacheSizeAsync("my-cache");
            _logger.LogInformation("Cache Size: {Size} entries", size);
        }
    }

    // ==================== EXAMPLE 6: Sliding Expiration ====================

    public class SlidingExpirationExample : ITransientDependency
    {
        private readonly IDistributedCache _cache;

        public SlidingExpirationExample(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<string> GetSessionDataAsync(string sessionId)
        {
            var key = $"session:{sessionId}";
            var data = await _cache.GetStringAsync(key);

            if (data == null)
            {
                data = CreateNewSession();
                await _cache.SetStringAsync(
                    key,
                    data,
                    new DistributedCacheEntryOptions
                    {
                        // Expires 30 minutes after last access
                        SlidingExpiration = TimeSpan.FromMinutes(30)
                    }
                );
            }
            else
            {
                // Refresh the sliding expiration
                await _cache.RefreshAsync(key);
            }

            return data;
        }

        private string CreateNewSession()
        {
            return Guid.NewGuid().ToString();
        }
    }

    // ==================== EXAMPLE 7: Absolute Expiration ====================

    public class AbsoluteExpirationExample : ITransientDependency
    {
        private readonly IDistributedCache _cache;

        public AbsoluteExpirationExample(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<string> GetDailyReportAsync(DateTime date)
        {
            var key = $"report:{date:yyyy-MM-dd}";
            var cachedReport = await _cache.GetStringAsync(key);

            if (cachedReport != null)
            {
                return cachedReport;
            }

            var report = await GenerateReportAsync(date);

            // Cache until end of day
            var endOfDay = date.Date.AddDays(1);
            await _cache.SetStringAsync(
                key,
                report,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpiration = endOfDay
                }
            );

            return report;
        }

        private async Task<string> GenerateReportAsync(DateTime date)
        {
            await Task.Delay(1000);
            return $"Report for {date:yyyy-MM-dd}";
        }
    }

    // ==================== EXAMPLE 8: Cache Aside Pattern ====================

    public class CacheAsidePatternExample : ITransientDependency
    {
        private readonly IDistributedCache<User> _cache;

        public CacheAsidePatternExample(IDistributedCache<User> cache)
        {
            _cache = cache;
        }

        // Read: Cache-Aside (Lazy Loading)
        public async Task<User> GetUserAsync(Guid userId)
        {
            return await _cache.GetOrAddAsync(
                userId.ToString(),
                async () => await LoadFromDatabaseAsync(userId),
                () => new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                }
            );
        }

        // Write: Write-Through
        public async Task UpdateUserAsync(User user)
        {
            // Update database
            await SaveToDatabaseAsync(user);

            // Update cache
            await _cache.SetAsync(
                user.Id.ToString(),
                user,
                new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
                }
            );
        }

        // Delete: Cache Invalidation
        public async Task DeleteUserAsync(Guid userId)
        {
            // Delete from database
            await DeleteFromDatabaseAsync(userId);

            // Remove from cache
            await _cache.RemoveAsync(userId.ToString());
        }

        private async Task<User> LoadFromDatabaseAsync(Guid userId)
        {
            await Task.Delay(100);
            return new User { Id = userId };
        }

        private async Task SaveToDatabaseAsync(User user)
        {
            await Task.Delay(100);
        }

        private async Task DeleteFromDatabaseAsync(Guid userId)
        {
            await Task.Delay(100);
        }
    }

    // ==================== EXAMPLE 9: Batch Operations ====================

    public class BatchOperationsExample : ITransientDependency
    {
        private readonly IDistributedCache _cache;

        public BatchOperationsExample(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task CacheMultipleItemsAsync()
        {
            var items = new[]
            {
                ("item1", "value1"),
                ("item2", "value2"),
                ("item3", "value3")
            };

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            };

            // Cache multiple items
            foreach (var (key, value) in items)
            {
                await _cache.SetStringAsync(key, value, options);
            }
        }

        public async Task RemoveMultipleItemsAsync(string[] keys)
        {
            foreach (var key in keys)
            {
                await _cache.RemoveAsync(key);
            }
        }
    }

    // ==================== EXAMPLE 10: Error Handling ====================

    public class ErrorHandlingExample : ITransientDependency
    {
        private readonly IDistributedCache _cache;
        private readonly Microsoft.Extensions.Logging.ILogger<ErrorHandlingExample> _logger;

        public ErrorHandlingExample(
            IDistributedCache cache,
            Microsoft.Extensions.Logging.ILogger<ErrorHandlingExample> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<string> GetDataWithFallbackAsync(string key)
        {
            try
            {
                var cachedData = await _cache.GetStringAsync(key);
                if (cachedData != null)
                {
                    return cachedData;
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't fail
                _logger.LogWarning(ex, "Cache get failed for key {Key}, falling back to database", key);
            }

            // Fallback to database
            return await LoadFromDatabaseAsync(key);
        }

        public async Task SetDataSafelyAsync(string key, string value)
        {
            try
            {
                await _cache.SetStringAsync(
                    key,
                    value,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
                    }
                );
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the operation
                _logger.LogWarning(ex, "Cache set failed for key {Key}", key);
                // Application continues working even if cache fails
            }
        }

        private async Task<string> LoadFromDatabaseAsync(string key)
        {
            await Task.Delay(100);
            return $"Data for {key}";
        }
    }
}

