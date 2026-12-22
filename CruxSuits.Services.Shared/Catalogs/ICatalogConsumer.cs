using System;
using System.Collections.Generic;
using System.Text;

namespace CruxSuits.Services.Shared.Catalogs;

public interface ICatalogConsumer<T> : ICatalogCache<T>
{
    Uri Endpoint { get; set; }
    Task<IEnumerable<T>> GetFromEndpointAsync(CancellationToken cancellationToken = default);
}
