# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-10-09

### Added
- Initial release of ABP Red Hat Data Grid Caching Module
- Full `IDistributedCache` implementation for ABP Framework
- Support for `IDistributedCache<T>` with automatic serialization
- Red Hat Data Grid REST API v2 integration
- HttpClient configuration with Polly retry policies
- Digest authentication support
- SSL/TLS certificate validation options
- Automatic cache creation when caches don't exist
- Multi-cache support for different data types
- Health check integration with ASP.NET Core
- Comprehensive configuration options
- Cache key prefixing for multi-tenancy support
- Configurable cache expiration (absolute and sliding)
- Error hiding to prevent cache failures from breaking applications
- Cache statistics and monitoring capabilities
- Comprehensive XML documentation
- NuGet package metadata and configuration

### Features
- ✅ Seamless ABP Framework integration
- ✅ Type-safe caching with `IDistributedCache<T>`
- ✅ Automatic retry policies with exponential backoff
- ✅ Health check endpoint integration
- ✅ Multiple named cache support
- ✅ Configurable TTL (Time To Live)
- ✅ Production-ready error handling
- ✅ Extensive logging support
- ✅ Docker and Kubernetes deployment ready

### Compatibility
- ABP Framework 8.3+
- .NET 8.0+
- Red Hat Data Grid 8.0+
- Infinispan 14.0+

## [Unreleased]

### Planned
- Binary serialization support for better performance
- Support for cache regions
- Bulk operations (GetMany, SetMany, RemoveMany)
- Metrics integration (Prometheus, OpenTelemetry)
- Advanced cache invalidation patterns
- Cache warming utilities
- Migration tools from other cache providers
- Performance benchmarks

---

[1.0.0]: https://github.com/mohamedhabibwork/Volo.Habib.Abp.Caching.RedHatDataGrid/releases/tag/v1.0.0

