using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CruxSuits.Services.Shared.Catalogs;

public static class CatalogServiceCollectionExtensions
{
    public static IServiceCollection AddCruxSuitsCatalogCache(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddMemoryCache();
        var redisConnectionString = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "CruxSuits:";
            });
        }
        else if (environment.IsDevelopment() || environment.IsEnvironment("Testing"))
            services.AddDistributedMemoryCache();
        else
            throw new InvalidOperationException("Connection string 'Redis' is required outside Development and Testing environments.");
        services.AddSingleton<CatalogNotificationWorker>();
        services.AddHostedService<CatalogNotificationWorker>(provider =>
            provider.GetRequiredService<CatalogNotificationWorker>());
        return services;
    }

}
