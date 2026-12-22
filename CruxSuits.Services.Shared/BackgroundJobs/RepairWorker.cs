using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.BackgroundJobs;

public sealed class RepairWorker<TFeature>(
    IServiceScopeFactory scopeFactory,
    ILogger<RepairWorker<TFeature>> logger,
    IReadOnlyList<TimeSpan>? retryDelays = null) : BackgroundService
{
    private static readonly TimeSpan[] DefaultRetryDelays =
        [TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(30)];
    private readonly IReadOnlyList<TimeSpan> _retryDelays = retryDelays ?? DefaultRetryDelays;

    private readonly Channel<Func<IServiceProvider, CancellationToken, Task<bool>>> _requests =
        Channel.CreateBounded<Func<IServiceProvider, CancellationToken, Task<bool>>>(
        new BoundedChannelOptions(1) { SingleReader = true, FullMode = BoundedChannelFullMode.DropWrite });

    /// <summary>Queues a retryable repair. Repeated requests for the same feature can share one pending repair.</summary>
    public void Schedule(Func<IServiceProvider, CancellationToken, Task<bool>> repair)
    {
        ArgumentNullException.ThrowIfNull(repair);
        _requests.Writer.TryWrite(repair);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var repair in _requests.Reader.ReadAllAsync(stoppingToken))
        {
            if (!await RetryAsync(repair, stoppingToken))
                logger.LogError("Repair for {Feature} exhausted its retry attempts.", typeof(TFeature).Name);
        }
    }

    private async Task<bool> RetryAsync(
        Func<IServiceProvider, CancellationToken, Task<bool>> repair, CancellationToken cancellationToken)
    {
        foreach (var delay in _retryDelays)
        {
            await Task.Delay(delay, cancellationToken);
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                if (await repair(scope.ServiceProvider, cancellationToken))
                    return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Could not run a repair attempt for {Feature}.", typeof(TFeature).Name);
            }
        }

        return false;
    }
}
