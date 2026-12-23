using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;
using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.ReferenceDatas.Cache.CountryName;

public sealed class CountryNameCatalogOwner(IMemoryCache memory,
    IDistributedCache distributedCache,
    string key,
    TimeSpan memoryTtl,
    TimeSpan redisTtl,
    ILogger logger,
    IServiceScopeFactory service,
    INotificationPublisher? notificationPublisher,
    CatalogNotificationWorker? notificationWorker = null)
    : CatalogOwner<CountryNameResponse>(memory,
        distributedCache,
        key,
        memoryTtl,
        redisTtl,
        logger, notificationWorker), ICountryNameCatalogOwner
{
    public override async Task NotifyCatalogChangedAsync(CancellationToken cancellationToken = default)
    {
        if (notificationPublisher is null) return;
        await notificationPublisher.PublishAsync(CountryNameCatalogChanged.ExchangeName,
            new CountryNameCatalogChanged(), cancellationToken);
    }

    public override async Task<IEnumerable<CountryNameResponse>> GetFromDataSourceAsync(CancellationToken cancellationToken = default)
    {
        await using var scope = service.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<ICountryNameRepository>();
        return await repository.GetAllAsync<CountryNameResponse>(cancellationToken: cancellationToken);
    }
}
