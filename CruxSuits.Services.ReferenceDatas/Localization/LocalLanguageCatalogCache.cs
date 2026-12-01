using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.ReferenceDatas.Services;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CruxSuits.Services.ReferenceDatas.Localization;

public class LocalLanguageCatalogCache : LanguageCatalogCache
{
    private readonly IServiceProvider _serviceProvider;
    public LocalLanguageCatalogCache(
        IServiceProvider serviceProvider,
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        IOptions<LanguageCatalogCacheOptions> options,
        ILogger<LanguageCatalogCache> logger,
        IHttpClientFactory? httpClientFactory = null,
        IConfiguration? configuration = null)
        : base(distributedCache, memoryCache, options, logger, httpClientFactory, configuration)
    {
        _serviceProvider = serviceProvider;
    }

    public override async Task<IReadOnlyList<LanguageResponse>?> GetFromEndpointAsync(CancellationToken cancellationToken)
    {
        ILanguageRepository languageRepository = _serviceProvider.GetRequiredService<ILanguageRepository>();
        ILanguageCatalogProvider provider = _serviceProvider.GetRequiredService<ILanguageCatalogProvider>();
        return await provider.LoadOnMissAsync(languageRepository, cancellationToken); 
    }
}
