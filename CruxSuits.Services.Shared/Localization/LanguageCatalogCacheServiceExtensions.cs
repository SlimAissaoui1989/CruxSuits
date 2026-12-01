using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using CruxSuits.Services.Shared.Messaging;

namespace CruxSuits.Services.Shared.Localization;

public static class LanguageCatalogCacheServiceExtensions
{
    public static WebApplicationBuilder AddCruxSuitsLanguageCatalogInvalidation(
        this WebApplicationBuilder builder,
        string microserviceName,
        Action<NotificationHandlerOverrides>? configureOverrides = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(microserviceName);
        if (!string.IsNullOrWhiteSpace(builder.Configuration["RabbitMq:ConnectionUri"]))
        {
            builder.Services.AddCruxSuitsRabbitMq(builder.Configuration);
            var overrides = new NotificationHandlerOverrides();
            configureOverrides?.Invoke(overrides);
            builder.Services.AddSingleton(new NotificationHandlerRegistry(microserviceName, overrides));
            builder.Services.AddHostedService<RabbitMqNotificationWorker>();
        }

        return builder;
    }

    public static WebApplicationBuilder AddCruxSuitsLanguageCatalogCache(this WebApplicationBuilder builder)
    {
        builder.Services.AddMemoryCache();
        builder.Services.Configure<LanguageCatalogCacheOptions>(
            builder.Configuration.GetSection(LanguageCatalogCacheOptions.SectionName));

        var redisConnectionString = builder.Configuration.GetConnectionString("Redis");
        if (!string.IsNullOrWhiteSpace(redisConnectionString))
        {
            builder.Services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "CruxSuits:";
            });
        }
        else if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Testing"))
        {
            builder.Services.AddDistributedMemoryCache();
        }
        else
        {
            throw new InvalidOperationException(
                "Connection string 'Redis' is required outside Development and Testing environments.");
        }

        builder.Services.AddSingleton<ILanguageCatalogCache, LanguageCatalogCache>();
        builder.Services.AddScoped<ILanguageRequestResolver, LanguageRequestResolver>();
        return builder;
    }
}
