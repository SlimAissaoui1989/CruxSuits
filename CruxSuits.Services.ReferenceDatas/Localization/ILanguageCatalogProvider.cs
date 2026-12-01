using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;

namespace CruxSuits.Services.ReferenceDatas.Localization;

public interface ILanguageCatalogProvider
{
    Task<IReadOnlyList<LanguageResponse>?> GetAsync(CancellationToken cancellationToken = default);
    Task RefreshAsync(ILanguageRepository repository, CancellationToken cancellationToken);
    Task<IReadOnlyList<LanguageResponse>> LoadOnMissAsync(ILanguageRepository repository, CancellationToken cancellationToken);
}
