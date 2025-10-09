# Project Structure

This document describes the structure and organization of the ABP Red Hat Data Grid Caching module.

## Directory Structure

```
Volo.Habib.Abp.Caching.RedHatDataGrid/
├── RedHatDataGrid/                          # Main module source code
│   ├── Habib.Abp.Caching.RedHatDataGrid.csproj   # Project file with NuGet metadata
│   ├── AbpRedHatDataGridModule.cs          # ABP module definition
│   ├── IRedHatDataGridCacheClient.cs       # Cache client interface
│   ├── RedHatDataGridCacheClient.cs        # REST API client implementation
│   ├── RedHatDataGridCache.cs              # IDistributedCache implementation
│   ├── RedHatDataGridOptions.cs            # Configuration options
│   ├── RedHatDataGridHealthCheck.cs        # Health check implementation
│   └── RedHatDataGridServiceCollectionExtensions.cs  # Extension methods
│
├── docs/                                    # Documentation
│   ├── README.md                           # Documentation index
│   └── GETTING_STARTED.md                  # Getting started guide
│
├── samples/                                 # Sample files
│   ├── appsettings.Development.json        # Development configuration
│   ├── appsettings.Production.json         # Production configuration
│   ├── docker-compose.yml                  # Docker Compose setup
│   └── UsageExamples.cs                    # Comprehensive code examples
│
├── README.md                               # Main package README
├── LICENSE                                 # MIT License
├── CHANGELOG.md                            # Version history
├── CONTRIBUTING.md                         # Contribution guidelines
├── QUICK_REFERENCE.md                      # Quick reference guide
├── .gitignore                              # Git ignore rules
├── Volo.Habib.Abp.Caching.RedHatDataGrid.abpsln              # ABP Studio solution file
├── build.sh                                # Linux/macOS build script
├── build.ps1                               # Windows build script
├── publish.sh                              # Linux/macOS publish script
├── publish.ps1                             # Windows publish script
└── icon.png.README                         # Package icon instructions
```

## Core Components

### 1. Module Layer (`AbpRedHatDataGridModule.cs`)

**Purpose:** ABP Framework module definition and service registration

**Responsibilities:**
- Register all services and dependencies
- Configure HttpClient with Polly retry policies
- Replace default `IDistributedCache` implementation
- Configure ABP caching options
- Register health checks

**Dependencies:**
- `AbpCachingModule` (ABP Framework)

### 2. Client Layer

#### `IRedHatDataGridCacheClient.cs`
**Purpose:** Define cache operations interface

**Methods:**
- `GetAsync` - Get cache entry
- `SetAsync` - Set cache entry with TTL
- `RemoveAsync` - Remove cache entry
- `ExistsAsync` - Check if entry exists
- `CreateCacheAsync` - Create new cache
- `CacheExistsAsync` - Check if cache exists
- `ClearCacheAsync` - Clear all entries
- `GetCacheSizeAsync` - Get cache size
- `GetCacheStatisticsAsync` - Get cache statistics
- `HealthCheckAsync` - Health check

#### `RedHatDataGridCacheClient.cs`
**Purpose:** REST API v2 client implementation

**Features:**
- HTTP communication with Data Grid
- Digest authentication
- Automatic cache creation
- Error handling and logging
- Timeout management

**API Endpoints Used:**
- `GET /rest/v2/caches/{cache}/{key}` - Get entry
- `PUT /rest/v2/caches/{cache}/{key}` - Set entry
- `DELETE /rest/v2/caches/{cache}/{key}` - Remove entry
- `HEAD /rest/v2/caches/{cache}/{key}` - Check existence
- `POST /rest/v2/caches/{cache}` - Create cache
- `POST /rest/v2/caches/{cache}?action=clear` - Clear cache
- `GET /rest/v2/caches/{cache}?action=size` - Get size
- `GET /rest/v2/caches/{cache}?action=stats` - Get statistics
- `GET /rest/v2/server` - Health check

### 3. Cache Layer

#### `RedHatDataGridCache.cs`
**Purpose:** `IDistributedCache` implementation for ABP Framework

**Features:**
- Implements standard .NET `IDistributedCache`
- Handles serialization (byte arrays)
- Converts cache options to TTL
- Error handling with optional hiding
- Supports refresh for sliding expiration

**Methods:**
- `Get/GetAsync` - Retrieve cached data
- `Set/SetAsync` - Store data with options
- `Refresh/RefreshAsync` - Reset sliding expiration
- `Remove/RemoveAsync` - Delete cached data

### 4. Configuration Layer

#### `RedHatDataGridOptions.cs`
**Purpose:** Configuration options for the module

**Categories:**
- **Connection:** BaseUrl, Username, Password, SSL validation
- **Cache:** Default cache name, template, auto-creation
- **Expiration:** Default TTL values
- **Resilience:** Retry count, delay
- **Behavior:** Error hiding, key prefix
- **Health:** Health check settings

### 5. Health Check Layer

#### `RedHatDataGridHealthCheck.cs`
**Purpose:** ASP.NET Core health check integration

**Features:**
- Connectivity verification
- Timeout handling
- Cache statistics reporting
- Detailed diagnostics

### 6. Extensions Layer

#### `RedHatDataGridServiceCollectionExtensions.cs`
**Purpose:** Helper methods for configuration

**Methods:**
- `AddRedHatDataGrid` - Register health check
- `ConfigureRedHatDataGrid` - Configure options

## Data Flow

```
Application Code
    ↓
IDistributedCache / IDistributedCache<T>
    ↓
RedHatDataGridCache (byte[] conversion)
    ↓
RedHatDataGridCacheClient (HTTP client)
    ↓
HttpClientFactory + Polly (retry)
    ↓
Red Hat Data Grid REST API
    ↓
Data Grid Server (distributed cache)
```

## Configuration Flow

```
appsettings.json
    ↓
IConfiguration
    ↓
AbpRedHatDataGridModule.PreConfigureServices
    ↓
IOptions<RedHatDataGridOptions>
    ↓
Services (Cache, Client, HealthCheck)
```

## Dependency Injection

### Registered Services

```csharp
// Transient (new instance per request)
services.AddTransient<IRedHatDataGridCacheClient, RedHatDataGridCacheClient>();

// Singleton (single instance)
services.Replace(ServiceDescriptor.Singleton<IDistributedCache, RedHatDataGridCache>());

// Health Check
services.AddHealthChecks().AddCheck<RedHatDataGridHealthCheck>();
```

## Build and Release Process

### Build Steps

1. **Clean:** Remove previous builds
2. **Restore:** Download dependencies
3. **Build:** Compile code
4. **Test:** Run unit and integration tests
5. **Pack:** Create NuGet package

### Publish Steps

1. **Verify:** Check package contents
2. **Test:** Test package locally
3. **Publish:** Push to NuGet.org
4. **Tag:** Create git release tag
5. **Document:** Update release notes

## Testing Strategy

### Unit Tests (Planned)

- Test individual components in isolation
- Mock external dependencies
- Test error handling
- Test configuration validation

### Integration Tests (Planned)

- Test with real Data Grid instance
- Test cache operations end-to-end
- Test retry policies
- Test health checks
- Test authentication

### Manual Testing

Use the provided `UsageExamples.cs` to test:
- Basic caching operations
- Type-safe caching
- Multiple caches
- Cache management
- Error scenarios

## Version Strategy

Following Semantic Versioning (SemVer):

- **MAJOR** (1.x.x): Breaking changes
- **MINOR** (x.1.x): New features (backward compatible)
- **PATCH** (x.x.1): Bug fixes

Current Version: **1.0.0**

## Dependencies

### Runtime Dependencies

```xml
<PackageReference Include="Volo.Abp.Caching" Version="8.3.*" />
<PackageReference Include="Microsoft.Extensions.Http.Polly" Version="8.0.*" />
<PackageReference Include="Polly" Version="8.4.*" />
<PackageReference Include="Microsoft.Extensions.Diagnostics.HealthChecks" Version="8.0.*" />
```

### Development Dependencies

```xml
<PackageReference Include="Microsoft.SourceLink.GitHub" Version="8.0.0" PrivateAssets="All" />
```

## Compatibility Matrix

| Component | Version |
|-----------|---------|
| .NET | 8.0+ |
| ABP Framework | 8.3+ |
| Red Hat Data Grid | 8.0+ |
| Infinispan | 14.0+ |

## Future Enhancements

### Planned Features

1. **Binary Serialization** - Better performance for large objects
2. **Bulk Operations** - GetMany, SetMany, RemoveMany
3. **Cache Regions** - Logical grouping of caches
4. **Metrics Integration** - Prometheus, OpenTelemetry
5. **Advanced Invalidation** - Pattern-based invalidation
6. **Cache Warming** - Pre-populate caches on startup
7. **Migration Tools** - From Redis/other providers

### Performance Optimizations

1. Connection pooling improvements
2. Compression support
3. Binary protocol support (Hot Rod)
4. Local caching layer (L1 cache)

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for guidelines on:
- Code style
- Testing requirements
- Documentation standards
- Pull request process

## Support and Resources

- **Documentation:** [docs/](docs/)
- **Examples:** [samples/](samples/)
- **Issues:** GitHub Issues
- **Discussions:** GitHub Discussions

---

Last Updated: October 9, 2025
Version: 1.0.0

