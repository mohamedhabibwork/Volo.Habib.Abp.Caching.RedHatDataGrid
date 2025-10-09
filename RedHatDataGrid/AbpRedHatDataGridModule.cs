using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Polly;
using Volo.Abp.Caching;
using Volo.Abp.Modularity;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// ABP Module for Red Hat Data Grid integration
/// This module replaces the default in-memory cache with Red Hat Data Grid distributed cache
/// </summary>
[DependsOn(typeof(AbpCachingModule))]
public class AbpRedHatDataGridModule : AbpModule
{
    /// <summary>
    /// Configuration section name for Red Hat Data Grid settings
    /// </summary>
    protected string ConfigurationSectionName => "RedHatDataGrid";
    
    /// <summary>
    /// HttpClient name for Red Hat Data Grid connections
    /// </summary>
    public static string CacheHttpClientName => "RedHatDataGrid";
    
    /// <summary>
    /// Default cache key prefix for multi-tenancy support
    /// </summary>
    protected string DefaultCacheKeyPrefix => "AbpApp";
    
    /// <summary>
    ///  Pre-configure the service configuration
    /// </summary>
    /// <param name="context"></param>
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        
        // Configure Red Hat Data Grid options
        context.Services.Configure<RedHatDataGridOptions>(
            configuration.GetSection(ConfigurationSectionName));
    }
    
    /// <summary>
    ///  Configure the service configuration
    /// </summary>
    /// <param name="context"></param>
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        var dataGridOptions = configuration.GetSection(ConfigurationSectionName).Get<RedHatDataGridOptions>() 
                            ?? new RedHatDataGridOptions();

        // Register HttpClientFactory for Data Grid
        ConfigureHttpClient(context.Services, dataGridOptions);

        // Register Data Grid cache client
        context.Services.AddTransient<IRedHatDataGridCacheClient, RedHatDataGridCacheClient>();

        // Replace the default IDistributedCache with Red Hat Data Grid implementation
        context.Services.Replace(ServiceDescriptor.Singleton<IDistributedCache, RedHatDataGridCache>());

        // Register health check if enabled
        if (dataGridOptions.EnableHealthChecks)
        {
            context.Services.AddHealthChecks()
                .AddRedHatDataGrid(
                    name: "RedHatDataGrid",
                    tags: new[] { "cache", "distributed-cache", "datagrid", "ready" });
        }

        // Configure ABP distributed cache options
        Configure<AbpDistributedCacheOptions>(options =>
        {
            // Global cache key prefix for multi-tenancy support
            // Use custom prefix if provided, otherwise use default
            if (string.IsNullOrEmpty(options.KeyPrefix))
            {
                options.KeyPrefix = dataGridOptions.CacheKeyPrefix ?? DefaultCacheKeyPrefix;
            }
            
            // Hide errors to prevent cache failures from breaking the application
            options.HideErrors = dataGridOptions.HideErrors;
            
            // Global cache entry options
            options.GlobalCacheEntryOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(
                    dataGridOptions.DefaultAbsoluteExpirationSeconds),
                SlidingExpiration = TimeSpan.FromSeconds(
                    dataGridOptions.DefaultSlidingExpirationSeconds)
            };
        });
    }
    
    /// <summary>
    ///  Configures the HttpClient for Red Hat Data Grid with authentication, SSL validation, and retry policies
    /// </summary>
    /// <param name="services"></param>
    /// <param name="options"></param>
    private void ConfigureHttpClient(IServiceCollection services, RedHatDataGridOptions options)
    {
        services.AddHttpClient(CacheHttpClientName, client =>
        {
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
            client.DefaultRequestHeaders.Add("Accept", "application/octet-stream");
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();

            // Configure Digest authentication if credentials are provided
            if (!string.IsNullOrEmpty(options.Username) && !string.IsNullOrEmpty(options.Password))
            {
                handler.Credentials = new System.Net.NetworkCredential(options.Username, options.Password);
                handler.PreAuthenticate = true;
            }

            // Configure SSL certificate validation
            if (!options.ValidateSslCertificate)
            {
                handler.ServerCertificateCustomValidationCallback = 
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            }

            return handler;
        })
        .AddPolicyHandler((serviceProvider, request) => 
            // Retry policy for Data Grid requests
            Policy<HttpResponseMessage>
                .Handle<HttpRequestException>()
                .Or<TaskCanceledException>()
                .WaitAndRetryAsync(
                    options.RetryCount,
                    retryAttempt => TimeSpan.FromMilliseconds(
                        options.RetryDelayMilliseconds * retryAttempt),
                    onRetry: (outcome, timespan, retryCount, context) =>
                    {
                        var logger = serviceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<AbpRedHatDataGridModule>>();
                        
                        logger.LogWarning(
                            "Retry {RetryCount} for Data Grid request after {Delay}ms. Error: {Error}",
                            retryCount, timespan.TotalMilliseconds, outcome.Exception?.Message);
                    }));
    }
}

