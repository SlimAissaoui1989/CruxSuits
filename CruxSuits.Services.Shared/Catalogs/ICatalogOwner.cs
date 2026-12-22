using System;
using System.Collections.Generic;
using System.Text;

namespace CruxSuits.Services.Shared.Catalogs;

public interface ICatalogOwner<T> : ICatalogCache<T>
{
    Task<IEnumerable<T>> GetFromDataSourceAsync(CancellationToken cancellationToken = default);
    Task PublishToRedisAsync(IEnumerable<T> snapshot, CancellationToken cancellationToken = default);
    Task RefreshAsync(IEnumerable<T> snapshot, CancellationToken cancellationToken = default);
    Task NotifyCatalogChangedAsync(CancellationToken cancellationToken = default);
}
