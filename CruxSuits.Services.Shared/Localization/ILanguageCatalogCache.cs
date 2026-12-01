using CruxSuits.Shared.DTOs.ReferenceDatas.Language;

namespace CruxSuits.Services.Shared.Localization;

public interface ILanguageCatalogCache
{
    Task<IReadOnlyList<LanguageResponse>?> GetAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LanguageResponse>?> GetFromMemoryOrDistributedCacheAsync(CancellationToken cancellationToken = default);
    IReadOnlyList<LanguageResponse>? GetFromMemory();
    Task<IReadOnlyList<LanguageResponse>?> GetFromDistributedCacheAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<LanguageResponse>?> GetFromEndpointAsync(CancellationToken cancellationToken);
    void CacheLocally(IReadOnlyList<LanguageResponse> languages);
    void InvalidateLocal();
}
