# ABP Red Hat Data Grid Caching - Documentation

This directory contains comprehensive documentation for the ABP Red Hat Data Grid Caching module, providing distributed caching capabilities using Red Hat Data Grid (Infinispan) via REST API v2.

## 📚 Documentation Index

### Quick Start
- **[Getting Started Guide](GETTING_STARTED.md)** - Step-by-step setup instructions
- **[Usage Examples](../samples/UsageExamples.cs)** - Comprehensive code examples
- **[Sample Configurations](../samples/)** - Configuration templates for different environments

### Main Documentation
- **[Main README](../README.md)** - Package overview and features
- **[CHANGELOG](../CHANGELOG.md)** - Version history and release notes
- **[LICENSE](../LICENSE)** - MIT License information

## How It Works

The implementation replaces the default `IDistributedCache` with our `RedHatDataGridCache` implementation. This means:

✅ **Both `IDistributedCache` and `IDistributedCache<T>` use Red Hat Data Grid automatically**

### Architecture Flow

```
┌─────────────────────────────────────────────────────────────────┐
│                     Your Application Code                        │
│                                                                  │
│  Uses either:                                                    │
│  • IDistributedCache (Standard .NET)                            │
│  • IDistributedCache<T> (ABP Framework - type-safe)             │
│  • IDistributedCache<TValue, TKey> (ABP - custom key type)      │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│              ABP Framework Caching Layer                         │
│                                                                  │
│  IDistributedCache<T> internally uses IDistributedCache         │
│  • Handles serialization/deserialization                        │
│  • Manages cache key prefixes                                   │
│  • Provides type safety                                         │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│          RedHatDataGridCache (IDistributedCache impl)           │
│                                                                  │
│  Our implementation that bridges .NET caching with Data Grid    │
│  • Converts cache options to TTL                                │
│  • Handles byte array serialization                             │
│  • Provides error handling and logging                          │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│         RedHatDataGridCacheClient (REST API Client)             │
│                                                                  │
│  HTTP client for Data Grid REST API v2                          │
│  • GET /rest/v2/caches/{cache}/{key}                           │
│  • PUT /rest/v2/caches/{cache}/{key}                           │
│  • DELETE /rest/v2/caches/{cache}/{key}                        │
│  • Built-in retry mechanism (Polly)                             │
│  • Automatic cache creation                                     │
└────────────────────────┬────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────────┐
│                   Red Hat Data Grid Server                       │
│                                                                  │
│  Distributed in-memory data store                               │
│  • REST API v2 endpoint                                         │
│  • Multiple cache templates                                     │
│  • Clustering support                                           │
│  • Persistence options                                          │
└─────────────────────────────────────────────────────────────────┘
```

## Key Points

### 1. Unified Cache Backend

When you inject either `IDistributedCache` or `IDistributedCache<T>`, both use the same Red Hat Data Grid backend:

```csharp
// Both of these use Red Hat Data Grid:

public class MyService
{
    // Standard .NET interface - uses Red Hat Data Grid
    private readonly IDistributedCache _cache;
    
    // ABP Framework generic interface - ALSO uses Red Hat Data Grid
    private readonly IDistributedCache<MyDto> _typedCache;
}
```

### 2. No Code Changes Required

Since we replaced `IDistributedCache` at the DI container level, all existing code continues to work:

```csharp
// In AbpRedHatDataGridModule.cs
context.Services.Replace(
    ServiceDescriptor.Singleton<IDistributedCache, RedHatDataGridCache>());
```

This means:
- ✅ All ABP framework features that use caching work automatically
- ✅ All your services using `IDistributedCache` work automatically
- ✅ All your services using `IDistributedCache<T>` work automatically
- ✅ No migration or code changes needed

### 3. Type-Safe Caching

ABP's `IDistributedCache<T>` provides type safety and automatic serialization:

```csharp
// Type-safe cache with automatic serialization/deserialization
private readonly IDistributedCache<UserDto> _userCache;

public async Task<UserDto> GetUserAsync(Guid userId)
{
    // Automatically serialized to JSON/bytes and stored in Red Hat Data Grid
    return await _userCache.GetOrAddAsync(
        userId.ToString(),
        async () => await _userRepository.GetAsync(userId),
        () => new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        }
    );
}
```

Behind the scenes:
1. `IDistributedCache<UserDto>` serializes `UserDto` to bytes
2. Calls `IDistributedCache.SetAsync(key, bytes, options)`
3. `RedHatDataGridCache` receives the call
4. `RedHatDataGridCacheClient` sends HTTP PUT to Data Grid
5. Data is stored in Red Hat Data Grid distributed cache

### 4. Cache Key Management

ABP automatically prefixes cache keys:

```csharp
// Your code
await _cache.SetStringAsync("user:123", "John Doe");

// Actual key in Red Hat Data Grid
// "AbpTestSolution:user:123"
```

For typed caches:
```csharp
// Your code
await _typedCache.SetAsync("123", new UserDto { ... });

// Actual key in Red Hat Data Grid
// "AbpTestSolution:c:UserDto,k:123"
```

This prefix is configured in `AbpRedHatDataGridModule`:
```csharp
Configure<AbpDistributedCacheOptions>(options =>
{
    options.KeyPrefix = "AbpTestSolution:";
});
```

## Components

### 1. RedHatDataGridOptions
Configuration class for connection settings, timeouts, and behavior.

### 2. IRedHatDataGridCacheClient / RedHatDataGridCacheClient
Low-level HTTP client for Data Grid REST API operations.

### 3. RedHatDataGridCache
`IDistributedCache` implementation that bridges .NET caching with Data Grid.

### 4. AbpRedHatDataGridModule
ABP module that:
- Registers all services
- Configures HttpClient with retry policies
- Replaces default `IDistributedCache` implementation
- Configures ABP caching options

### 5. RedHatDataGridHealthCheck
Health check for monitoring Data Grid connectivity.

## Configuration

All settings are in `appsettings.json` under `RedHatDataGrid` section:

```json
{
  "RedHatDataGrid": {
    "BaseUrl": "http://localhost:11222",
    "Username": "admin",
    "Password": "changeme",
    "DefaultCacheName": "abptestsolution-cache",
    "CacheTemplate": "distributed-cache",
    "AutoCreateCache": true,
    ...
  }
}
```

## Usage Examples

See `Examples/CacheServiceExample.cs` for comprehensive examples of:
- Using `IDistributedCache` (standard .NET)
- Using `IDistributedCache<T>` (ABP type-safe)
- Using `IDistributedCache<TValue, TKey>` (custom key types)
- Cache invalidation patterns
- Complex caching scenarios

## Testing

To verify both interfaces use Red Hat Data Grid:

1. **Start Data Grid**:
   ```bash
   docker-compose -f etc/docker-compose/docker-compose.datagrid.yml up -d
   ```

2. **Run your application**

3. **Make some cache calls** using either interface

4. **Check Data Grid console**:
   - Open http://localhost:11222/console
   - Login: admin / changeme
   - View caches → abptestsolution-cache
   - You'll see entries from both `IDistributedCache` and `IDistributedCache<T>`

5. **Or use REST API**:
   ```bash
   # Check cache size
   curl -u admin:changeme \
     "http://localhost:11222/rest/v2/caches/abptestsolution-cache?action=size"
   ```

## Benefits

### Why Both Interfaces Work Automatically

The magic happens at the dependency injection level:

```csharp
// In AbpRedHatDataGridModule.cs
context.Services.Replace(
    ServiceDescriptor.Singleton<IDistributedCache, RedHatDataGridCache>());
```

This single line ensures:
1. Any direct usage of `IDistributedCache` → `RedHatDataGridCache`
2. ABP's `IDistributedCache<T>` internally uses `IDistributedCache` → `RedHatDataGridCache`
3. All ABP features (permission caching, setting caching, etc.) → `RedHatDataGridCache`

### Distributed Caching Benefits

With Red Hat Data Grid, you get:
- ✅ **Distributed**: Share cache across multiple application instances
- ✅ **Scalable**: Add more Data Grid nodes as needed
- ✅ **Persistent**: Optional persistence to disk
- ✅ **Fast**: In-memory performance
- ✅ **Reliable**: Automatic replication and failover
- ✅ **Feature-rich**: Queries, indexing, events, cross-site replication

## Troubleshooting

### "Cache entries not appearing in Data Grid"

**Possible causes**:
1. Check if Data Grid is running
2. Verify connection settings in appsettings.json
3. Check application logs for errors
4. Verify health check endpoint: `/health-status`

### "Getting old/stale data"

**Possible causes**:
1. Check cache expiration settings
2. Verify TTL is being passed correctly
3. Check Data Grid cache configuration

### "Performance issues"

**Solutions**:
1. Adjust `RequestTimeoutSeconds`
2. Configure retry policies
3. Consider using local caching for frequently accessed data
4. Check network latency between app and Data Grid

## Support

For issues or questions:
1. Check application logs
2. Check Data Grid logs: `docker logs abptestsolution-datagrid`
3. Review health check status: `/health-ui`
4. Consult documentation in `/docs` folder

## External Resources

- **[Infinispan Getting Started Guide](https://infinispan.org/get-started/)** - Official quick setup guide for Infinispan/Data Grid
- **[Red Hat Data Grid REST API Documentation](https://docs.redhat.com/en/documentation/red_hat_data_grid/8.0/html/data_grid_rest_api/rest_v2_api)** - Complete REST API v2 reference for advanced operations

