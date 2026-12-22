using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Catalogs;

public abstract class CatalogCache<T>(IMemoryCache memory,
    IDistributedCache distributedCache,
    string key,
    TimeSpan memoryTtl,
    ILogger logger) : ICatalogCache<T>
{
    private readonly SemaphoreSlim _missGate = new(1, 1);

    protected IDistributedCache DistributedCache { get; } = distributedCache;

    protected string Key { get; } = key;

    public async Task<IEnumerable<T>> GetAsync(CancellationToken cancellationToken = default)
    {
        await _missGate.WaitAsync(cancellationToken);
        try
        {
            if (TryGetFromMemory(out var cached)) return cached;
            cancellationToken.ThrowIfCancellationRequested();
            var redis = await ReadFromRedisAsync(cancellationToken);
            return redis ?? await LoadOnMissAsync(cancellationToken);
        }
        finally { _missGate.Release(); }
    }

    public bool TryGetFromMemory(out T[] snapshot)
    {
        if (memory.TryGetValue(Key, out T[]? cached) && cached is not null)
        {
            snapshot = cached;
            return true;
        }
        snapshot = [];
        return false;
    }

    public async Task<T[]?> ReadFromRedisAsync(CancellationToken cancellationToken)
    {
        T[]? snapshot;
        try
        {
            var bytes = await DistributedCache.GetAsync(Key, cancellationToken);
            snapshot = bytes is null ? null : JsonSerializer.Deserialize<T[]>(bytes);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (Exception exception)
        {
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogWarning(exception, "Could not read catalog {Key} from Redis.", Key);
            return null;
        }
        cancellationToken.ThrowIfCancellationRequested();
        return snapshot is null ? null : StoreInMemory(snapshot);
    }

    protected abstract Task<IEnumerable<T>> LoadOnMissAsync(CancellationToken cancellationToken = default);

    protected T[] StoreInMemory(IEnumerable<T> snapshot)
    {
        var materialized = snapshot.ToArray();
        if (memoryTtl > TimeSpan.Zero) memory.Set(Key, materialized, memoryTtl);
        return materialized;
    }
}
