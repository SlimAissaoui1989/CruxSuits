using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Catalogs;

public abstract class CatalogOwner<T>(IMemoryCache memory,
    IDistributedCache distributedCache,
    string key,
    TimeSpan memoryTtl,
    TimeSpan redisTtl,
    ILogger logger,
    CatalogNotificationWorker? notificationWorker = null)
    : CatalogCache<T>(memory, distributedCache, key, memoryTtl, logger), ICatalogOwner<T>
{
    private readonly SemaphoreSlim _publishGate = new(1, 1);

    public abstract Task<IEnumerable<T>> GetFromDataSourceAsync(CancellationToken cancellationToken = default);

    public virtual Task NotifyCatalogChangedAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public Task PublishToRedisAsync(IEnumerable<T> snapshot, CancellationToken cancellationToken = default)
        => DistributedCache.SetAsync(Key, JsonSerializer.SerializeToUtf8Bytes(snapshot.ToArray()),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = redisTtl }, cancellationToken);

    public virtual async Task RefreshAsync(IEnumerable<T> snapshot,
        CancellationToken cancellationToken = default)
    {
        var materialized = snapshot.ToArray();
        await _publishGate.WaitAsync(cancellationToken);
        try
        {
            await PublishToRedisAsync(materialized, cancellationToken);
            if (await ReadFromRedisAsync(cancellationToken) is null)
                throw new InvalidOperationException("Published catalog snapshot could not be read back from Redis.");
            StoreInMemory(materialized);
            notificationWorker?.Schedule(Key, NotifyCatalogChangedAsync);
        }
        finally { _publishGate.Release(); }
    }

    protected override async Task<IEnumerable<T>> LoadOnMissAsync(CancellationToken cancellationToken = default)
    {
        await _publishGate.WaitAsync(cancellationToken);
        try
        {
            var materialized = (await GetFromDataSourceAsync(cancellationToken)).ToArray();
            await PublishToRedisAsync(materialized, cancellationToken);
            return StoreInMemory(materialized);
        }
        finally { _publishGate.Release(); }
    }
}
