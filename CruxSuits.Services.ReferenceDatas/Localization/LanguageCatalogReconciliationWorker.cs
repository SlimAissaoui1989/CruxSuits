using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;

namespace CruxSuits.Services.ReferenceDatas.Localization;

/// <summary>Rebuilds the language snapshot from the database after startup and periodically.</summary>
public sealed class LanguageCatalogReconciliationWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<LanguageCatalogReconciliationWorker> logger) : BackgroundService
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(2);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(RefreshInterval);
        do
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var repository = scope.ServiceProvider.GetRequiredService<ILanguageRepository>();
                var provider = scope.ServiceProvider.GetRequiredService<ILanguageCatalogProvider>();
                await provider.RefreshAsync(repository, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Could not reconcile the language catalog from the database.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
