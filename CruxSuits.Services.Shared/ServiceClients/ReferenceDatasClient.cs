using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;

namespace CruxSuits.Services.Shared.ServiceClients
{
    public sealed class ReferenceDatasClient : IReferenceDatasClient
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;
        private readonly ILanguageCatalogCache? _languageCatalog;
        private readonly IIdentityClient _identityClient;

        public ReferenceDatasClient(HttpClient client, IConfiguration configuration, ILanguageCatalogCache languageCatalog,
            IIdentityClient identityClient)
        {
            _client = client;
            _configuration = configuration;
            _languageCatalog = languageCatalog;
            _identityClient = identityClient;
        }

        public Task<bool> CountryExistsAsync(string countryId, CancellationToken cancellationToken) =>
            ExistsAsync($"api/v1/Countries/{countryId}/exists", cancellationToken);

        public async Task<IReadOnlyList<LanguageResponse>?> GetLanguagesAsync(
            CancellationToken cancellationToken)
        {
            if (_languageCatalog == null) return [];

            var languages = await _languageCatalog.GetAsync(cancellationToken);
            return languages as IReadOnlyList<LanguageResponse> ?? languages.ToArray();
        }

        public async Task<bool> LocalityExistsAsync(string localityId, CancellationToken cancellationToken)
        {
            if (GetLocalityIdParts(localityId) is null)
                return false;

            using var response = await SendLookupAsync($"api/v1/Localities/{Uri.EscapeDataString(localityId)}/exists", cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return false;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<bool>(cancellationToken);
        }

        public async Task<string?> GetLocalityNameAsync(string localityId, string languageId, CancellationToken cancellationToken)
        {
            if (GetLocalityIdParts(localityId) is null || string.IsNullOrWhiteSpace(languageId)
                || !languageId.All(char.IsAsciiLetter))
                return null;

            var path = $"api/v1/Localities/{Uri.EscapeDataString(localityId)}/names/{Uri.EscapeDataString(languageId)}/value";
            using var response = await SendLookupAsync(path, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<string>(cancellationToken);
        }

        private static string[]? GetLocalityIdParts(string? localityId)
        {
            var parts = localityId?.Split('-');
            return parts is { Length: 3 } && parts.All(part => part.Length > 0 && part.All(char.IsAsciiLetterOrDigit))
                ? parts
                : null;
        }

        private async Task<bool> ExistsAsync(string path, CancellationToken cancellationToken)
        {
            using var response = await SendLookupAsync(path, cancellationToken);
            return response.StatusCode switch
            {
                HttpStatusCode.OK => true,
                HttpStatusCode.NotFound => false,
                _ => throw new HttpRequestException("ReferenceDatas returned an unexpected response.", null, response.StatusCode)
            };
        }

        private async Task<HttpResponseMessage> SendLookupAsync(string path, CancellationToken cancellationToken)
        {
            var baseUri = _configuration.GetBaseAddress("ReferenceDatas:BaseUrl");
            var accessToken = await _identityClient.GetServiceAccessTokenAsync("reference-data.api", cancellationToken);
            using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(baseUri, path));
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            return await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }

    }
}
