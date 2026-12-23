using CruxSuits.Services.ReferenceDatas.Cache.CountryName;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.ReferenceDatas.Cache.Language;

public sealed class LanguageCatalogOwner(IMemoryCache memory,
    IDistributedCache distributedCache,
    string key,
    TimeSpan memoryTtl,
    TimeSpan redisTtl,
    ILogger logger,
    IServiceScopeFactory service,
    INotificationPublisher? notificationPublisher,
    CatalogNotificationWorker? notificationWorker = null)
    : CatalogOwner<LanguageResponse>(memory,
        distributedCache,
        key,
        memoryTtl,
        redisTtl,
        logger, notificationWorker), ILanguageCatalogOwner
{
    public override async Task NotifyCatalogChangedAsync(CancellationToken cancellationToken = default)
    {
        if (notificationPublisher is null) return;
        await notificationPublisher.PublishAsync(LanguageCatalogChanged.ExchangeName,
            new LanguageCatalogChanged(), cancellationToken);
    }

    public override async Task<IEnumerable<LanguageResponse>> GetFromDataSourceAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = service.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<ILanguageRepository>();
        return await repository.GetAllAsync<LanguageResponse>(cancellationToken: cancellationToken);
    }
}

