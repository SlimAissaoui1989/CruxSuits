using System.Text.Json;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CruxSuits.Services.Shared.Localization;

public class LanguageCatalogCache : ILanguageCatalogCache
{
    public const string EndpointClientName = "LanguageCatalogEndpoint";
    private const string LastKnownGoodSuffix = ":last-known-good";
    private static readonly JsonSerializerOptions SerializerOptions = new() { PropertyNamingPolicy = null };

    private readonly IDistributedCache _distributedCache;
    private readonly IMemoryCache _memoryCache;
    private readonly LanguageCatalogCacheOptions _options;
    private readonly ILogger<LanguageCatalogCache> _logger;
    private readonly IHttpClientFactory? _httpClientFactory;
    private readonly IConfiguration? _configuration;
    private readonly object _localCacheLock = new();
    private long _localCacheGeneration;

    public LanguageCatalogCache(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        IOptions<LanguageCatalogCacheOptions> options,
        ILogger<LanguageCatalogCache> logger,
        IHttpClientFactory? httpClientFactory = null,
        IConfiguration? configuration = null)
    {
        _distributedCache = distributedCache;
        _memoryCache = memoryCache;
        _options = options.Value;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public virtual async Task<IReadOnlyList<LanguageResponse>?> GetAsync(CancellationToken cancellationToken = default)
        => await GetFromMemoryOrDistributedCacheAsync(cancellationToken) ?? await GetFromEndpointAsync(cancellationToken);
    public virtual async Task<IReadOnlyList<LanguageResponse>?> GetFromMemoryOrDistributedCacheAsync(CancellationToken cancellationToken = default)
        => GetFromMemory() ?? await GetFromDistributedCacheAsync(cancellationToken);

    public virtual IReadOnlyList<LanguageResponse>? GetFromMemory() =>
        _memoryCache.TryGetValue(_options.RedisLanguageKey, out IReadOnlyList<LanguageResponse>? languages)
            ? languages
            : null;

    public virtual async Task<IReadOnlyList<LanguageResponse>?> GetFromDistributedCacheAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                long generation;
                lock (_localCacheLock)
                    generation = _localCacheGeneration;

                var snapshot = await _distributedCache.GetAsync(_options.RedisLanguageKey, cancellationToken);
                var languages = snapshot is null ? null : JsonSerializer.Deserialize<LanguageResponse[]>(snapshot, SerializerOptions);
                lock (_localCacheLock)
                {
                    if (generation != _localCacheGeneration)
                        continue;

                    if (languages is not null)
                        StoreLocally(languages);
                    return languages;
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not read the language catalog from the distributed cache.");
            return null;
        }
    }

    public virtual async Task<IReadOnlyList<LanguageResponse>?> GetFromEndpointAsync(CancellationToken cancellationToken)
    {
        if (_httpClientFactory is null || _configuration is null)
            return null;

        try
        {
            using var client = _httpClientFactory.CreateClient(EndpointClientName);
            if (client.BaseAddress is null)
                return null;

            var token = await new ReferenceDatasClient(client, _configuration).GetServiceAccessTokenAsync(cancellationToken);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            LanguageResponse[] languages = (await client.GetFromJsonAsync<LanguageResponse[]>("api/v1/Languages", cancellationToken))!;
            return languages;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or InvalidOperationException or OperationCanceledException)
        {
            _logger.LogWarning(exception, "Could not load the language catalog from ReferenceDatas.");
            return null;
        }
    }

    public void CacheLocally(IReadOnlyList<LanguageResponse> languages)
    {
        lock (_localCacheLock)
        {
            _localCacheGeneration++;
            StoreLocally(languages);
        }
    }

    public void InvalidateLocal()
    {
        lock (_localCacheLock)
        {
            _localCacheGeneration++;
            _memoryCache.Remove(_options.RedisLanguageKey);
        }
    }

    private void StoreLocally(IReadOnlyList<LanguageResponse> languages)
    {
        if (_options.LocalCacheTtl > TimeSpan.Zero)
            _memoryCache.Set(_options.RedisLanguageKey, languages, _options.LocalCacheTtl);
        else
            _memoryCache.Remove(_options.RedisLanguageKey);
    }
}
