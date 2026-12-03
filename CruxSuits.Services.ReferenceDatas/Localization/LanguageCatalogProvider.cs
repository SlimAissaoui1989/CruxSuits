using System.Text.Json;
using CruxSuits.Services.Shared.BackgroundJobs;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace CruxSuits.Services.ReferenceDatas.Localization;

public sealed class LanguageCatalogProvider : ILanguageCatalogProvider
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { PropertyNamingPolicy = null };
    private readonly ILanguageCatalogCache _languageCatalogCache;
    private readonly ILogger<LanguageCatalogProvider> _logger;
    private readonly LanguageCatalogCacheOptions _options;
    private readonly IDistributedCache _distributedCache;
    private readonly INotificationPublisher? _notificationPublisher;
    private readonly RepairWorker<LanguageCatalogProvider>? _repairWorker;
    private readonly SemaphoreSlim _publicationGate = new(1);

    public LanguageCatalogProvider(
        ILanguageCatalogCache languageCatalogCache,
        ILogger<LanguageCatalogProvider> logger,
        IOptions<LanguageCatalogCacheOptions> options,
        IDistributedCache distributedCache,
        INotificationPublisher? notificationPublisher = null,
        RepairWorker<LanguageCatalogProvider>? repairWorker = null)
    {
        _languageCatalogCache = languageCatalogCache;
        _logger = logger;
        _options = options.Value;
        _distributedCache = distributedCache;
        _notificationPublisher = notificationPublisher;
        _repairWorker = repairWorker;
    }

    public Task<IReadOnlyList<LanguageResponse>?> GetAsync(CancellationToken cancellationToken = default)
        => _languageCatalogCache.GetFromMemoryOrDistributedCacheAsync(cancellationToken);

    public async Task RefreshAsync(ILanguageRepository repository, CancellationToken cancellationToken)
    {
        if (!await TryRefreshAsync(repository, cancellationToken))
            _repairWorker?.Schedule(RepairAsync);
    }

    private static Task<bool> RepairAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        var repository = services.GetRequiredService<ILanguageRepository>();
        var provider = services.GetRequiredService<LanguageCatalogProvider>();
        return provider.TryRefreshAsync(repository, cancellationToken);
    }

    private async Task<bool> TryRefreshAsync(ILanguageRepository repository, CancellationToken cancellationToken)
    {
        try
        {
            var (_, published) = await LoadAndPublishAsync(repository, checkCache: false, cancellationToken);
            if (!published)
                return false;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not refresh the language catalog after a language change.");
            return false;
        }

        if (_notificationPublisher is not null)
        {
            try
            {
                await _notificationPublisher.PublishAsync(
                    LanguageCatalogChanged.ExchangeName, new LanguageCatalogChanged(), cancellationToken);
            }
            catch (Exception exception)
            {
                _logger.LogWarning(exception, "Language catalog was written to Redis, but the invalidation notification failed.");
            }
        }

        return true;
    }

    public async Task<IReadOnlyList<LanguageResponse>> LoadOnMissAsync(
        ILanguageRepository repository, CancellationToken cancellationToken)
    {
        var (languages, published) = await LoadAndPublishAsync(repository, checkCache: true, cancellationToken);
        if (!published)
            _repairWorker?.Schedule(RepairAsync);
        return languages;
    }

    private async Task<(IReadOnlyList<LanguageResponse> Languages, bool Published)> LoadAndPublishAsync(
        ILanguageRepository repository, bool checkCache, CancellationToken cancellationToken)
    {
        await _publicationGate.WaitAsync(cancellationToken);
        try
        {
            if (checkCache && await GetAsync(cancellationToken) is { } cached)
                return (cached, true);

            var languages = await repository.GetAllAsync<LanguageResponse>(cancellationToken: cancellationToken);
            return (languages, await PublishSnapshotAsync(languages, cancellationToken));
        }
        finally
        {
            _publicationGate.Release();
        }
    }

    private async Task<bool> PublishSnapshotAsync(IEnumerable<LanguageResponse> languages, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(languages);

        LanguageResponse[] snapshot = languages.ToArray();

        _languageCatalogCache.CacheLocally(snapshot);

        try
        {
            var serializedSnapshot = JsonSerializer.SerializeToUtf8Bytes(snapshot, SerializerOptions);
            var cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _options.RedisCacheTtl
            };

            await _distributedCache.SetAsync(
                _options.RedisLanguageKey,
                serializedSnapshot,
                cacheOptions,
                cancellationToken);
            return true;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Publishing the language catalog to the distributed cache was cancelled.");
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not publish the language catalog to the distributed cache.");
        }

        return false;
    }
}
