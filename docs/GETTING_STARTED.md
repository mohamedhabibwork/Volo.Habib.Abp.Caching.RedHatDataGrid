# Getting Started with ABP Red Hat Data Grid Caching

This guide will walk you through setting up and using the ABP Red Hat Data Grid Caching module in your project.

## Prerequisites

- .NET 8.0 SDK or later
- ABP Framework 8.3 or later
- Red Hat Data Grid 8.0+ or Infinispan 14.0+ (see [Installation](#red-hat-data-grid-installation))

## Step 1: Install the Package

Add the NuGet package to your project:

```bash
dotnet add package Habib.Abp.Caching.RedHatDataGrid
```

Or add it to your `.csproj` file:

```xml
<PackageReference Include="Habib.Abp.Caching.RedHatDataGrid" Version="1.0.0" />
```

## Step 2: Add Module Dependency

In your ABP module class, add the `AbpRedHatDataGridModule` dependency:

```csharp
using Volo.Habib.Abp.Caching.RedHatDataGrid;
using Volo.Abp.Modularity;

[DependsOn(
    typeof(AbpRedHatDataGridModule),
    // ... other dependencies
)]
public class YourApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        // Your configuration here
    }
}
```

## Step 3: Red Hat Data Grid Installation

### Option A: Docker (Recommended for Development)

Run Red Hat Data Grid using Docker:

```bash
docker run -it -p 11222:11222 \
  -e USER=admin \
  -e PASS=password \
  quay.io/infinispan/server:15.2
```

> **Note:** For the latest setup instructions, see the [Infinispan Getting Started Guide](https://infinispan.org/get-started/)

### Option B: Docker Compose

Create a `docker-compose.yml` file:

```yaml
version: '3.8'
services:
  datagrid:
    image: quay.io/infinispan/server:15.0
    ports:
      - "11222:11222"
    environment:
      - USER=admin
      - PASS=password
```

Then run:

```bash
docker-compose up -d
```

### Option C: Kubernetes

For production deployments, see the [Red Hat Data Grid Operator documentation](https://infinispan.org/docs/infinispan-operator/main/operator.html).

### Additional Resources

- **[Infinispan Getting Started Guide](https://infinispan.org/get-started/)** - Official quick start guide
- **[Red Hat Data Grid REST API Documentation](https://docs.redhat.com/en/documentation/red_hat_data_grid/8.0/html/data_grid_rest_api/rest_v2_api)** - Complete REST API v2 reference

### Verify Installation

Once Data Grid is running, verify by visiting:
- Web Console: http://localhost:11222/console
- Login: admin / password

## Step 4: Configure the Module

Add configuration to your `appsettings.json`:

```json
{
  "RedHatDataGrid": {
    "BaseUrl": "http://localhost:11222",
    "Username": "admin",
    "Password": "password",
    "DefaultCacheName": "my-app-cache",
    "CacheKeyPrefix": "MyApp",
    "AutoCreateCache": true,
    "DefaultAbsoluteExpirationSeconds": 3600,
    "DefaultSlidingExpirationSeconds": 600,
    "EnableHealthChecks": true
  }
}
```

### Environment-Specific Configuration

#### Development (`appsettings.Development.json`):

```json
{
  "RedHatDataGrid": {
    "BaseUrl": "http://localhost:11222",
    "Username": "admin",
    "Password": "password",
    "ValidateSslCertificate": false,
    "HideErrors": true
  }
}
```

#### Production (`appsettings.Production.json`):

```json
{
  "RedHatDataGrid": {
    "BaseUrl": "https://datagrid.production.com:11222",
    "Username": "admin",
    "Password": "${DATAGRID_PASSWORD}",
    "ValidateSslCertificate": true,
    "HideErrors": true,
    "RetryCount": 5
  }
}
```

**Important:** For production, use environment variables or secret management for sensitive data.

## Step 5: Use Caching in Your Code

### Basic String Caching

```csharp
using Microsoft.Extensions.Caching.Distributed;
using Volo.Abp.DependencyInjection;

public class MyService : ITransientDependency
{
    private readonly IDistributedCache _cache;

    public MyService(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<string> GetDataAsync(string key)
    {
        // Get from cache
        var cachedValue = await _cache.GetStringAsync(key);
        if (cachedValue != null)
        {
            return cachedValue;
        }

        // Load from source
        var value = await LoadDataAsync(key);

        // Store in cache
        await _cache.SetStringAsync(
            key, 
            value,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
            }
        );

        return value;
    }
}
```

### Type-Safe Caching

```csharp
using Volo.Abp.Caching;
using Volo.Abp.DependencyInjection;

public class UserDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}

public class UserService : ITransientDependency
{
    private readonly IDistributedCache<UserDto> _userCache;

    public UserService(IDistributedCache<UserDto> userCache)
    {
        _userCache = userCache;
    }

    public async Task<UserDto> GetUserAsync(Guid userId)
    {
        return await _userCache.GetOrAddAsync(
            userId.ToString(),
            async () => await LoadUserFromDatabaseAsync(userId),
            () => new DistributedCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(15)
            }
        );
    }

    public async Task InvalidateUserCacheAsync(Guid userId)
    {
        await _userCache.RemoveAsync(userId.ToString());
    }
}
```

## Step 6: Enable Health Checks (Optional)

Add health check endpoint to your application:

```csharp
public override void OnApplicationInitialization(ApplicationInitializationContext context)
{
    var app = context.GetApplicationBuilder();
    
    app.UseRouting();
    app.UseEndpoints(endpoints =>
    {
        // Add health check endpoint
        endpoints.MapHealthChecks("/health");
        
        // Or with filtering
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready")
        });
    });
}
```

Test the health check:

```bash
curl http://localhost:5000/health
```

## Step 7: Test Your Setup

### Create a Test Controller

```csharp
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Caching;

[Route("api/cache-test")]
public class CacheTestController : AbpController
{
    private readonly IDistributedCache<string> _cache;

    public CacheTestController(IDistributedCache<string> cache)
    {
        _cache = cache;
    }

    [HttpGet("set/{key}/{value}")]
    public async Task<IActionResult> SetAsync(string key, string value)
    {
        await _cache.SetAsync(
            key, 
            value,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            }
        );
        return Ok($"Set {key} = {value}");
    }

    [HttpGet("get/{key}")]
    public async Task<IActionResult> GetAsync(string key)
    {
        var value = await _cache.GetAsync(key);
        return value != null ? Ok(value) : NotFound();
    }

    [HttpDelete("{key}")]
    public async Task<IActionResult> RemoveAsync(string key)
    {
        await _cache.RemoveAsync(key);
        return Ok($"Removed {key}");
    }
}
```

### Test the Cache

```bash
# Set a value
curl http://localhost:5000/api/cache-test/set/test-key/test-value

# Get the value
curl http://localhost:5000/api/cache-test/get/test-key

# Remove the value
curl -X DELETE http://localhost:5000/api/cache-test/test-key
```

### Verify in Data Grid Console

1. Open http://localhost:11222/console
2. Login with admin/password
3. Navigate to "Data Container" → "my-app-cache"
4. You should see your cached entries

## Troubleshooting

### Cannot Connect to Data Grid

**Error:** `Connection refused` or `Unable to connect`

**Solutions:**
1. Verify Data Grid is running: `docker ps`
2. Check if port 11222 is accessible: `curl http://localhost:11222/rest/v2/server`
3. Verify BaseUrl in configuration matches your Data Grid URL
4. Check firewall rules

### Authentication Failed

**Error:** `401 Unauthorized`

**Solutions:**
1. Verify username and password in configuration
2. Check Data Grid user configuration
3. Ensure credentials match between app and Data Grid

### Cache Not Working

**Error:** No error, but values not cached

**Solutions:**
1. Enable debug logging to see cache operations
2. Check if `AutoCreateCache` is enabled
3. Verify cache name in configuration
4. Check expiration settings (values may be expiring immediately)

### Health Check Failing

**Error:** Health check returns Unhealthy

**Solutions:**
1. Check Data Grid server status
2. Increase `HealthCheckTimeoutSeconds`
3. Verify network connectivity
4. Check application logs for details

## Next Steps

- 📖 Read the [Full Documentation](../README.md)
- 💡 See [Usage Examples](../samples/UsageExamples.cs)
- 🚀 Learn about [Production Deployment](PRODUCTION_DEPLOYMENT.md)
- 🔧 Explore [Advanced Configuration](ADVANCED_CONFIGURATION.md)

## Common Patterns

### Cache-Aside Pattern

```csharp
public async Task<User> GetUserAsync(Guid id)
{
    return await _cache.GetOrAddAsync(
        id.ToString(),
        async () => await _repository.GetAsync(id)
    );
}
```

### Write-Through Pattern

```csharp
public async Task UpdateUserAsync(User user)
{
    await _repository.UpdateAsync(user);
    await _cache.SetAsync(user.Id.ToString(), user);
}
```

### Cache Invalidation

```csharp
public async Task DeleteUserAsync(Guid id)
{
    await _repository.DeleteAsync(id);
    await _cache.RemoveAsync(id.ToString());
}
```

## Performance Tips

1. **Use Sliding Expiration** for frequently accessed data
2. **Use Absolute Expiration** for data that changes on schedule
3. **Keep Cache Keys Short** for better memory usage
4. **Use Type-Safe Caching** for complex objects
5. **Enable HideErrors** to prevent cache failures from breaking your app

## Support

If you encounter issues:

1. Check the [Troubleshooting](#troubleshooting) section
2. Review application logs
3. Check Data Grid logs: `docker logs <container-id>`
4. Open an issue on [GitHub](https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/issues)

---

**Congratulations!** 🎉 You've successfully set up ABP Red Hat Data Grid Caching in your application.

