# Quick Reference Guide

## Installation

```bash
dotnet add package Habib.Abp.Caching.RedHatDataGrid
```

## Module Setup

```csharp
[DependsOn(typeof(AbpRedHatDataGridModule))]
public class YourModule : AbpModule { }
```

## Configuration

```json
{
  "RedHatDataGrid": {
    "BaseUrl": "http://localhost:11222",
    "Username": "admin",
    "Password": "password",
    "DefaultCacheName": "my-cache"
  }
}
```

## Basic Usage

### String Caching

```csharp
// Inject
private readonly IDistributedCache _cache;

// Get
var value = await _cache.GetStringAsync("key");

// Set
await _cache.SetStringAsync("key", "value", new DistributedCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
});

// Remove
await _cache.RemoveAsync("key");
```

### Type-Safe Caching

```csharp
// Inject
private readonly IDistributedCache<UserDto> _cache;

// Get or Add
var user = await _cache.GetOrAddAsync(
    userId.ToString(),
    async () => await LoadUserAsync(userId),
    () => new DistributedCacheEntryOptions { ... }
);

// Set
await _cache.SetAsync(userId.ToString(), user);

// Remove
await _cache.RemoveAsync(userId.ToString());
```

## Expiration Options

```csharp
// Absolute Expiration (expires at specific time)
new DistributedCacheEntryOptions
{
    AbsoluteExpiration = DateTimeOffset.Now.AddHours(1)
}

// Relative Expiration (expires after duration)
new DistributedCacheEntryOptions
{
    AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
}

// Sliding Expiration (expires if not accessed)
new DistributedCacheEntryOptions
{
    SlidingExpiration = TimeSpan.FromMinutes(30)
}
```

## Advanced Operations

### Multiple Caches

```csharp
// Inject
private readonly IRedHatDataGridCacheClient _client;

// Use different caches
await _client.SetAsync("users-cache", "key", data);
await _client.SetAsync("products-cache", "key", data);
```

### Cache Management

```csharp
// Check if exists
var exists = await _client.ExistsAsync("cache-name", "key");

// Get size
var size = await _client.GetCacheSizeAsync("cache-name");

// Clear cache
await _client.ClearCacheAsync("cache-name");

// Get statistics
var stats = await _client.GetCacheStatisticsAsync("cache-name");

// Health check
var isHealthy = await _client.HealthCheckAsync();
```

## Health Checks

```csharp
// Enable in configuration
"EnableHealthChecks": true

// Access endpoint
GET /health

// Or with filtering
endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
```

## Docker Quick Start

```bash
docker run -it -p 11222:11222 \
  -e USER=admin \
  -e PASS=password \
  quay.io/infinispan/server:15.0
```

## Common Patterns

### Cache-Aside

```csharp
return await _cache.GetOrAddAsync(
    key,
    async () => await LoadFromDatabaseAsync(key)
);
```

### Write-Through

```csharp
await SaveToDatabaseAsync(data);
await _cache.SetAsync(key, data);
```

### Cache Invalidation

```csharp
await DeleteFromDatabaseAsync(id);
await _cache.RemoveAsync(id.ToString());
```

## Configuration Options

| Option | Default | Description |
|--------|---------|-------------|
| `BaseUrl` | `http://localhost:11222` | Data Grid URL |
| `Username` | `admin` | Authentication username |
| `Password` | `password` | Authentication password |
| `DefaultCacheName` | `default-cache` | Default cache name |
| `AutoCreateCache` | `true` | Auto-create caches |
| `CacheKeyPrefix` | `AbpApp` | Key prefix |
| `DefaultAbsoluteExpirationSeconds` | `3600` | Default expiration (1h) |
| `DefaultSlidingExpirationSeconds` | `600` | Default sliding (10m) |
| `RetryCount` | `3` | Retry attempts |
| `HideErrors` | `true` | Hide cache errors |
| `EnableHealthChecks` | `true` | Enable health checks |

## Troubleshooting

### Connection Issues

```bash
# Verify Data Grid is running
curl http://localhost:11222/rest/v2/server

# Check logs
docker logs <container-id>
```

### Debug Logging

```json
{
  "Logging": {
    "LogLevel": {
      "Volo.Habib.Abp.Caching.RedHatDataGrid": "Debug"
    }
  }
}
```

## Environment Variables

```bash
RedHatDataGrid__BaseUrl=http://datagrid:11222
RedHatDataGrid__Username=admin
RedHatDataGrid__Password=secret
```

## Links

- 📖 [Full Documentation](README.md)
- 🚀 [Getting Started](docs/GETTING_STARTED.md)
- 💡 [Usage Examples](samples/UsageExamples.cs)
- 🐛 [Report Issues](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/issues)

## External Resources

- 🔧 [Infinispan Getting Started Guide](https://infinispan.org/get-started/) - Official quick setup guide
- 📚 [Red Hat Data Grid REST API Documentation](https://docs.redhat.com/en/documentation/red_hat_data_grid/8.0/html/data_grid_rest_api/rest_v2_api) - Complete REST API v2 reference

