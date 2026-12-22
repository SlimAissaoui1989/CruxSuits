namespace CruxSuits.Services.Shared.Catalogs;

public interface ICatalogCache<T>
{
    Task<IEnumerable<T>> GetAsync(CancellationToken cancellationToken = default);
    bool TryGetFromMemory(out T[] snapshot);
    Task<T[]?> ReadFromRedisAsync(CancellationToken cancellationToken = default);
}
