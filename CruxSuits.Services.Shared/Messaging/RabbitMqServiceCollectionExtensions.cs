using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Messaging;

public static class RabbitMqServiceCollectionExtensions
{
    public static IServiceCollection AddCruxSuitsRabbitMq(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<RabbitMqOptions>()
            .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
            .Validate(options => Uri.TryCreate(options.ConnectionUri, UriKind.Absolute, out var uri)
                && uri.Scheme is "amqp" or "amqps" && !string.IsNullOrWhiteSpace(uri.Host),
                "RabbitMq:ConnectionUri must be an absolute AMQP or AMQPS URI with a host.")
            .ValidateOnStart();

        services.AddSingleton<INotificationPublisher, RabbitMqNotificationPublisher>();
        return services;
    }

    public static IServiceCollection AddCruxSuitsRabbitMqConsumer(
        this IServiceCollection services, IConfiguration configuration, string microserviceName,
        string exchangeName, Func<IServiceProvider, CancellationToken, Task> refresh)
    {
        if (string.IsNullOrWhiteSpace(configuration[$"{RabbitMqOptions.SectionName}:ConnectionUri"]))
            return services;

        ArgumentException.ThrowIfNullOrWhiteSpace(microserviceName);
        ArgumentException.ThrowIfNullOrWhiteSpace(exchangeName);
        ArgumentNullException.ThrowIfNull(refresh);
        services.AddCruxSuitsRabbitMq(configuration);
        services.AddSingleton(rootProvider => new NotificationSubscription(exchangeName,
            (provider, _, token) => refresh(provider, token),
            token => refresh(rootProvider, token)));
        services.AddSingleton(provider => new NotificationHandlerRegistry(microserviceName,
            new NotificationHandlerOverrides(), provider.GetServices<NotificationSubscription>()));
        services.AddSingleton<INotificationReconnect>(provider => provider.GetRequiredService<NotificationHandlerRegistry>());
        services.AddHostedService<RabbitMqNotificationWorker>();
        return services;
    }
}
