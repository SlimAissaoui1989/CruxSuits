using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;

public sealed class LanguageCatalogCache : CatalogConsumer<LanguageResponse>, ILanguageCatalogCache
{
    public const string EndpointClientName = "LanguageCatalogEndpoint";

    public LanguageCatalogCache(IMemoryCache memoryCache, IDistributedCache distributedCache,
        IHttpClientFactory httpClientFactory, ILogger<LanguageCatalogCache> logger,
        IConfiguration configuration)
        : base(memoryCache, distributedCache, LanguageCatalogCacheOptions.RedisLanguageKey, LanguageCatalogCacheOptions.LocalCacheTtl,
            logger, httpClientFactory.CreateClient(EndpointClientName), configuration, "reference-data.api")
    {
        var baseUri = ReferenceDatasClient.GetBaseAddress(configuration);
        Endpoint = new Uri(baseUri, LanguageCatalogCacheOptions.Endpoint);
    }
}
