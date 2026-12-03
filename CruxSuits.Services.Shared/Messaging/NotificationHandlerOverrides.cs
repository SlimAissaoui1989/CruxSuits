namespace CruxSuits.Services.Shared.Messaging;

public sealed class NotificationHandlerOverrides
{
    private readonly Dictionary<string, Dictionary<string, NotificationHandler>> _overrides =
        new(StringComparer.OrdinalIgnoreCase);

    public void Set(string microserviceName, string exchangeName, NotificationHandler handler)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(microserviceName);
        ArgumentException.ThrowIfNullOrWhiteSpace(exchangeName);
        ArgumentNullException.ThrowIfNull(handler);
        if (!NotificationHandlerRegistry.IsRegistered(exchangeName))
            throw new ArgumentException("The exchange must be registered before its handler can be overridden.", nameof(exchangeName));

        if (!_overrides.TryGetValue(microserviceName, out var handlers))
        {
            handlers = new Dictionary<string, NotificationHandler>(StringComparer.Ordinal);
            _overrides.Add(microserviceName, handlers);
        }

        handlers[exchangeName] = handler;
    }

    public NotificationHandler? Find(string microserviceName, string exchangeName) =>
        _overrides.TryGetValue(microserviceName, out var handlers)
            ? handlers.GetValueOrDefault(exchangeName)
            : null;

}
