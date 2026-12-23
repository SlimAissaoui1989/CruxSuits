using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.ReferenceDatas.Workers;

public sealed class OutboxMessageWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxMessageWorker> logger) : BackgroundService
{
    private const int BatchSize = 100;
    private static readonly TimeSpan IdleDelay = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan FailureDelay = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var (pendingCount, hadPublishFailure) = await ProcessBatchAsync(stoppingToken);
                if (hadPublishFailure)
                    await Task.Delay(FailureDelay, stoppingToken);
                else if (pendingCount < BatchSize)
                    await Task.Delay(IdleDelay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Outbox relay failed. Retrying after {RetryDelay}.", FailureDelay);
                try
                {
                    await Task.Delay(FailureDelay, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
            }
        }
    }

    private async Task<(int PendingCount, bool HadPublishFailure)> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IReferenceDataUnitOfWork>();
        var repository = scope.ServiceProvider.GetRequiredService<IOutboxMessageRepository>();
        var publisher = scope.ServiceProvider.GetRequiredService<INotificationPublisher>();
        var pending = await repository.GetPendingBatchAsync(BatchSize, cancellationToken);
        var hadPublishFailure = false;

        foreach (var message in pending)
        {
            try
            {
                using var document = JsonDocument.Parse(message.Payload);
                await publisher.PublishAsync(message.ExchangeName, document.RootElement, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                hadPublishFailure = true;
                logger.LogWarning(exception, "Could not publish outbox message {EventId} to {ExchangeName}; it will be retried.",
                    message.Id, message.ExchangeName);
                continue;
            }

            await repository.RemoveAsync(message, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return (pending.Count, hadPublishFailure);
    }
}
