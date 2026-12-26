using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CruxSuits.Services.Shared.ServiceClients;

public sealed class IdentityClient(IHttpClientFactory httpClientFactory, IConfiguration configuration) : IIdentityClient
{
    public const string TokenClientName = "IdentityTokenEndpoint";

    public async Task<string> GetServiceAccessTokenAsync(string scope, CancellationToken cancellationToken)
    {
        var tokenEndpoint = configuration["Identity:TokenEndpoint"];
        var clientId = configuration["ServiceClient:ClientId"];
        var clientSecret = configuration["ServiceClient:ClientSecret"];
        if (!ServiceAddressExtensions.TryGetEndpoint(tokenEndpoint, out var tokenUri))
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
        using var client = httpClientFactory.CreateClient(TokenClientName);
        using var tokenResponse = await client.SendAsync(tokenRequest, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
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

