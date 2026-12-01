using System.Collections.Frozen;
using CruxSuits.Services.Shared.Localization;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Shared.Messaging;

public delegate Task NotificationHandler(
    IServiceProvider services, ReadOnlyMemory<byte> body, CancellationToken cancellationToken);

internal sealed class NotificationHandlerRegistry(string microserviceName, NotificationHandlerOverrides overrides)
{
    private static readonly FrozenDictionary<string, NotificationHandler?> DefaultHandlers =
        new Dictionary<string, NotificationHandler?>(StringComparer.Ordinal)
        {
            [LanguageCatalogChanged.ExchangeName] = RemoveLanguageCatalogFromMemoryAsync
        }.ToFrozenDictionary(StringComparer.Ordinal);

    public string MicroserviceName { get; } = microserviceName;

    public IEnumerable<string> ExchangeNames => DefaultHandlers.Keys;

    internal static bool IsRegistered(string exchangeName) => DefaultHandlers.ContainsKey(exchangeName);

    public NotificationHandler? Find(string microserviceName, string exchangeName) =>
        DefaultHandlers.TryGetValue(exchangeName, out var defaultHandler)
            ? overrides.Find(microserviceName, exchangeName) ?? defaultHandler
            : null;

    private static Task RemoveLanguageCatalogFromMemoryAsync(
        IServiceProvider services, ReadOnlyMemory<byte> body, CancellationToken cancellationToken)
    {
        services.GetRequiredService<ILanguageCatalogCache>().InvalidateLocal();
        return Task.CompletedTask;
    }
}
