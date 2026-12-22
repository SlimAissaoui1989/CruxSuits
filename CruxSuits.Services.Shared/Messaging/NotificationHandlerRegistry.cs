using System.Collections.Frozen;

namespace CruxSuits.Services.Shared.Messaging;

public delegate Task NotificationHandler(
    IServiceProvider services, ReadOnlyMemory<byte> body, CancellationToken cancellationToken);

public interface INotificationReconnect
{
    Task OnReconnectAsync(CancellationToken cancellationToken);
}

internal sealed record NotificationSubscription(string Exchange, NotificationHandler Handler,
    Func<CancellationToken, Task> Reconnect);

internal sealed class NotificationHandlerRegistry(
    string microserviceName, NotificationHandlerOverrides overrides,
    IEnumerable<NotificationSubscription>? subscriptions = null) : INotificationReconnect
{
    private readonly FrozenDictionary<string, NotificationSubscription> _subscriptions =
        (subscriptions ?? []).ToFrozenDictionary(subscription => subscription.Exchange, StringComparer.Ordinal);

    public string MicroserviceName { get; } = microserviceName;

    public IEnumerable<string> ExchangeNames => _subscriptions.Keys;

    public NotificationHandler? Find(string microserviceName, string exchangeName) =>
        _subscriptions.TryGetValue(exchangeName, out var subscription)
            ? overrides.Find(microserviceName, exchangeName) ?? subscription.Handler
            : null;

    public Task OnReconnectAsync(CancellationToken cancellationToken)
        => Task.WhenAll(_subscriptions.Values.Select(subscription => subscription.Reconnect(cancellationToken)));
}
