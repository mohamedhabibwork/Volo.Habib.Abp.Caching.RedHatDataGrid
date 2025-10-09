using System;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Configuration options for Red Hat Data Grid integration
/// </summary>
public class RedHatDataGridOptions
{
    /// <summary>
    /// Base URL of the Red Hat Data Grid REST API endpoint
    /// Example: https://localhost:11222 or http://datagrid-server:11222
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:11222";

    /// <summary>
    /// Username for authentication
    /// </summary>
    public string? Username { get; set; } = "admin";

    /// <summary>
    /// Password for authentication
    /// </summary>
    public string? Password { get; set; } = "password";

    /// <summary>
    /// Default cache name to use for distributed caching
    /// If not specified, will use "default-cache"
    /// </summary>
    public string DefaultCacheName { get; set; } = "default-cache";

    /// <summary>
    /// Cache template to use when creating new caches
    /// Available templates: distributed-cache, replicated-cache, invalidation-cache, local-cache
    /// </summary>
    public string? CacheTemplate { get; set; } = "distributed-cache";

    /// <summary>
    /// Default absolute expiration time in seconds for cache entries
    /// </summary>
    public int DefaultAbsoluteExpirationSeconds { get; set; } = 3600; // 1 hour

    /// <summary>
    /// Default sliding expiration time in seconds for cache entries
    /// </summary>
    public int DefaultSlidingExpirationSeconds { get; set; } = 600; // 10 minutes

    /// <summary>
    /// Request timeout in seconds
    /// </summary>
    public int RequestTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Enable automatic cache creation if cache doesn't exist
    /// </summary>
    public bool AutoCreateCache { get; set; } = true;

    /// <summary>
    /// Content type for cache entries (default: application/octet-stream)
    /// Supports: application/json, application/xml, text/plain, application/octet-stream
    /// </summary>
    public string ContentType { get; set; } = "application/octet-stream";

    /// <summary>
    /// Enable SSL/TLS certificate validation
    /// Set to false for development environments with self-signed certificates
    /// </summary>
    public bool ValidateSslCertificate { get; set; } = true;

    /// <summary>
    /// Retry count for failed requests
    /// </summary>
    public int RetryCount { get; set; } = 3;

    /// <summary>
    /// Retry delay in milliseconds
    /// </summary>
    public int RetryDelayMilliseconds { get; set; } = 1000;

    /// <summary>
    /// Cache key prefix for multi-tenancy support
    /// If not set, will use "AbpApp" as default
    /// </summary>
    public string? CacheKeyPrefix { get; set; }

    /// <summary>
    /// Hide cache errors to prevent cache failures from breaking the application
    /// When true, cache operations that fail will be logged but won't throw exceptions
    /// </summary>
    public bool HideErrors { get; set; } = true;

    /// <summary>
    /// Enable health checks for Red Hat Data Grid connectivity
    /// </summary>
    public bool EnableHealthChecks { get; set; } = true;

    /// <summary>
    /// Health check timeout in seconds
    /// </summary>
    public int HealthCheckTimeoutSeconds { get; set; } = 5;
}

