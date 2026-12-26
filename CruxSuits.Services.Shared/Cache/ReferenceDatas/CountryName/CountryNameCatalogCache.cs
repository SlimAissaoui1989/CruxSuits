using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;

public sealed class CountryNameCatalogCache : CatalogConsumer<CountryNameResponse>, ICountryNameCatalogCache
{
    public const string EndpointClientName = "CountryNameCatalogEndpoint";

    public CountryNameCatalogCache(IMemoryCache memoryCache, IDistributedCache distributedCache,
        IHttpClientFactory httpClientFactory, ILogger<CountryNameCatalogCache> logger,
        IConfiguration configuration, IIdentityClient identityClient)
        : base(memoryCache, distributedCache, CountryNameCatalogCacheOptions.RedisCountryNameKey,
            CountryNameCatalogCacheOptions.LocalCacheTtl, logger,
            httpClientFactory.CreateClient(EndpointClientName), identityClient, "reference-data.api")
    {
        var baseUri = configuration.GetBaseAddress("ReferenceDatas:BaseUrl");
        Endpoint = new Uri(baseUri, CountryNameCatalogCacheOptions.Endpoint);
    }
}
