using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Volo.Habib.Abp.Caching.RedHatDataGrid;

/// <summary>
/// Extension methods for configuring Red Hat Data Grid services
/// </summary>
public static class RedHatDataGridServiceCollectionExtensions
{
    /// <summary>
    /// Adds Red Hat Data Grid health check to the service collection
    /// </summary>
    /// <param name="builder">The health checks builder</param>
    /// <param name="name">The health check name (default: "redhat-datagrid")</param>
    /// <param name="failureStatus">The failure status (default: Unhealthy)</param>
    /// <param name="tags">The health check tags</param>
    /// <returns>The health checks builder</returns>
    public static IHealthChecksBuilder AddRedHatDataGrid(
        this IHealthChecksBuilder builder,
        string name = "redhat-datagrid",
        HealthStatus? failureStatus = null,
        string[]? tags = null)
    {
        return builder.AddCheck<RedHatDataGridHealthCheck>(
            name,
            failureStatus ?? HealthStatus.Unhealthy,
            tags ?? new[] { "cache", "distributed-cache", "datagrid" });
    }

    /// <summary>
    /// Configures Red Hat Data Grid options using a configuration section
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configuration">The configuration</param>
    /// <param name="sectionName">The configuration section name (default: "RedHatDataGrid")</param>
    /// <returns>The service collection</returns>
    public static IServiceCollection ConfigureRedHatDataGrid(
        this IServiceCollection services,
        IConfiguration configuration,
        string sectionName = "RedHatDataGrid")
    {
        services.Configure<RedHatDataGridOptions>(
            configuration.GetSection(sectionName));

        return services;
    }

    /// <summary>
    /// Configures Red Hat Data Grid options using an action
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configureOptions">The configuration action</param>
    /// <returns>The service collection</returns>
    public static IServiceCollection ConfigureRedHatDataGrid(
        this IServiceCollection services,
        Action<RedHatDataGridOptions> configureOptions)
    {
        services.Configure(configureOptions);
        return services;
    }
}

