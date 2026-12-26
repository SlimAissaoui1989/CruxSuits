using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Shared.ServiceClients;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Shared.Catalogs;

public class CatalogConsumer<T>(IMemoryCache memory, IDistributedCache distributedCache,
    string key, TimeSpan memoryTtl, ILogger logger, HttpClient client, IIdentityClient identityClient, string destinationScope)
    : CatalogCache<T>(memory, distributedCache, key, memoryTtl, logger), ICatalogConsumer<T>
{
    public Uri Endpoint { get; set; } = null!;

    public virtual async Task<IEnumerable<T>> GetFromEndpointAsync(CancellationToken cancellationToken = default)
    {
        var endpoint = Endpoint;
        if (!ServiceAddressExtensions.IsValidEndpoint(endpoint))
            throw new InvalidOperationException("Catalog Endpoint must be an absolute HTTPS URL or a loopback HTTP URL.");
        var token = await identityClient.GetServiceAccessTokenAsync(destinationScope, cancellationToken);
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        // TODO: Review authenticated request sending when designing the Identity token flow; see FEATURE_BACKLOG.md#issue-user-context-service-tokens.
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T[]>(cancellationToken: cancellationToken)
            ?? throw new JsonException("Catalog endpoint returned a null payload.");
    }

    protected override async Task<IEnumerable<T>> LoadOnMissAsync(CancellationToken cancellationToken = default)
    {
        IEnumerable<T> snapshot = await GetFromEndpointAsync(cancellationToken);
        return StoreInMemory(snapshot);
    }
}
