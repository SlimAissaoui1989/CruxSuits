using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Catalogs;

public sealed class CatalogNotificationWorker(ILogger<CatalogNotificationWorker> logger) : BackgroundService
{
    private readonly Channel<(string Key, Func<CancellationToken, Task> Notify)> _queue =
        Channel.CreateUnbounded<(string, Func<CancellationToken, Task>)>(
            new UnboundedChannelOptions { SingleReader = true, AllowSynchronousContinuations = false });
    private readonly ConcurrentDictionary<string, byte> _queued = new(StringComparer.Ordinal);
    private const int MaxRetries = 5;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(5);

    public void Schedule(string catalogKey, Func<CancellationToken, Task> notify)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogKey);
        ArgumentNullException.ThrowIfNull(notify);
        if (!_queued.TryAdd(catalogKey, 0)) return;
        if (!_queue.Writer.TryWrite((catalogKey, notify))) _queued.TryRemove(catalogKey, out _);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var request in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            _queued.TryRemove(request.Key, out _);
            await RetryAsync(request.Key, request.Notify, stoppingToken);
        }
    }

    private async Task RetryAsync(string key, Func<CancellationToken, Task> notify,
        CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt <= MaxRetries; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                await notify(cancellationToken);
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception,
                    "Could not publish catalog notification {CatalogKey} on attempt {Attempt} of {TotalAttempts}.",
                    key, attempt + 1, MaxRetries + 1);
                if (attempt == MaxRetries) return;
                await Task.Delay(RetryDelay, cancellationToken);
            }
        }
    }
}
