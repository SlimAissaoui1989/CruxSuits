using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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
}
