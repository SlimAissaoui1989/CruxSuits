using Microsoft.AspNetCore.Http;

namespace CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;

public interface ILanguageRequestResolver
{
    Task<string> ResolveAsync(HttpRequest request, CancellationToken cancellationToken = default);
}
