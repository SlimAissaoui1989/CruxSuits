using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;

namespace CruxSuits.Services.Shared.ServiceClients
{
    public sealed class ReferenceDatasClient : IReferenceDatasClient
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _configuration;

        public ReferenceDatasClient(HttpClient client, IConfiguration configuration)
        {
            _client = client;
            _configuration = configuration;
        }

        public Task<bool> CountryExistsAsync(string countryId, CancellationToken cancellationToken) =>
            ExistsAsync($"api/v1/Countries/{countryId}/exists", cancellationToken);

        public async Task<IReadOnlyList<LanguageResponse>?> GetLanguagesAsync(
            CancellationToken cancellationToken)
        {
            using var response = await SendLookupAsync("api/v1/Languages", cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<LanguageResponse[]>(cancellationToken);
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
            var baseUri = GetBaseAddress(_configuration);
            var accessToken = await GetServiceAccessTokenAsync(cancellationToken);
            using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(baseUri, path));
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

            return await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }

        public static Uri GetBaseAddress(IConfiguration configuration)
        {
            if (!Uri.TryCreate(configuration["ReferenceDatas:BaseUrl"], UriKind.Absolute, out var baseUri)
                || (baseUri.Scheme != Uri.UriSchemeHttps && !(baseUri.IsLoopback && baseUri.Scheme == Uri.UriSchemeHttp))
                || baseUri.UserInfo.Length != 0 || baseUri.Query.Length != 0 || baseUri.Fragment.Length != 0)
            {
                throw new InvalidOperationException("ReferenceDatas:BaseUrl must be an absolute HTTPS URL or a loopback HTTP URL.");
            }

            return new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/");
        }

        internal async Task<string> GetServiceAccessTokenAsync(CancellationToken cancellationToken)
            => await GetServiceAccessTokenAsync("reference-data.api", cancellationToken);

        internal async Task<string> GetServiceAccessTokenAsync(string scope, CancellationToken cancellationToken)
        {
            var tokenEndpoint = _configuration["Identity:TokenEndpoint"];
            var clientId = _configuration["ServiceClient:ClientId"];
            var clientSecret = _configuration["ServiceClient:ClientSecret"];
            if (!Uri.TryCreate(tokenEndpoint, UriKind.Absolute, out var tokenUri)
                || (tokenUri.Scheme != Uri.UriSchemeHttps && !(tokenUri.IsLoopback && tokenUri.Scheme == Uri.UriSchemeHttp))
                || tokenUri.UserInfo.Length != 0 || tokenUri.Query.Length != 0 || tokenUri.Fragment.Length != 0)
            {
                throw new InvalidOperationException("Identity:TokenEndpoint must be an absolute HTTPS URL or a loopback HTTP URL.");
            }

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                throw new InvalidOperationException("Service client credentials are required for ReferenceDatas lookups.");

            using var tokenRequest = new HttpRequestMessage(HttpMethod.Post, tokenUri)
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["client_id"] = clientId,
                    ["client_secret"] = clientSecret,
                    ["scope"] = scope
                })
            };
            using var tokenResponse = await _client.SendAsync(tokenRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!tokenResponse.IsSuccessStatusCode)
                throw new HttpRequestException("Identity returned an unexpected response for service authentication.", null, tokenResponse.StatusCode);

            using var tokenJson = await JsonDocument.ParseAsync(await tokenResponse.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            if (!tokenJson.RootElement.TryGetProperty("access_token", out var accessToken)
                || accessToken.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(accessToken.GetString()))
            {
                throw new InvalidOperationException("Identity did not return a service access token.");
            }

            return accessToken.GetString()!;
        }
    }
}
