using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.ReferenceDatas.Localization;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Services.Shared.BackgroundJobs;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Localization;

public sealed class LanguageCatalogProviderTests
{
    private readonly Mock<ILanguageRepository> _repository = new();
    private readonly Mock<ILanguageCatalogCache> _cache = new(MockBehavior.Strict);
    private readonly Mock<IDistributedCache> _distributedCache = new(MockBehavior.Strict);
    private readonly LanguageCatalogCacheOptions _options = new()
    {
        RedisLanguageKey = "test:languages",
        RedisCacheTtl = TimeSpan.FromHours(3)
    };
    private readonly LanguageCatalogProvider _provider;

    public LanguageCatalogProviderTests() =>
        _provider = new(_cache.Object, NullLogger<LanguageCatalogProvider>.Instance,
            Options.Create(_options), _distributedCache.Object);

    #region GetAsync

    // Verifies that the provider reads the cache without triggering the HTTP fallback.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task GetAsync_ReturnsCacheResult(bool hasSnapshot)
    {
        using var cancellation = new CancellationTokenSource();
        IReadOnlyList<LanguageResponse>? snapshot = hasSnapshot ? CreateLanguages() : null;
        _cache.Setup(cache => cache.GetFromMemoryOrDistributedCacheAsync(cancellation.Token))
            .ReturnsAsync(snapshot);

        Assert.Same(snapshot, await _provider.GetAsync(cancellation.Token));
        _cache.Verify(cache => cache.GetFromMemoryOrDistributedCacheAsync(cancellation.Token), Times.Once);
        _cache.VerifyNoOtherCalls();
    }

    #endregion

    #region RefreshAsync

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RefreshAsync_HandlesRedisOrBrokerFailure(bool redisFails)
    {
        var publisher = new Mock<INotificationPublisher>();
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, CancellationToken.None))
            .ReturnsAsync(CreateLanguages().ToList());
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        var redisWrite = _distributedCache.Setup(cache => cache.SetAsync(_options.RedisLanguageKey,
            It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), CancellationToken.None));
        if (redisFails)
            redisWrite.ThrowsAsync(new InvalidOperationException("Redis unavailable"));
        else
            redisWrite.Returns(Task.CompletedTask);
        publisher.Setup(value => value.PublishAsync(LanguageCatalogChanged.ExchangeName,
                It.IsAny<LanguageCatalogChanged>(), CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("Broker unavailable"));
        var provider = new LanguageCatalogProvider(_cache.Object, NullLogger<LanguageCatalogProvider>.Instance,
            Options.Create(_options), _distributedCache.Object, publisher.Object);

        await provider.RefreshAsync(_repository.Object, CancellationToken.None);

        publisher.Verify(value => value.PublishAsync(LanguageCatalogChanged.ExchangeName,
            It.IsAny<LanguageCatalogChanged>(), CancellationToken.None), redisFails ? Times.Never() : Times.Once());
    }

    [Fact]
    public async Task RefreshAsync_WaitsForRedisBeforePublishingNotification()
    {
        var redisWrite = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var publisher = new Mock<INotificationPublisher>();
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, CancellationToken.None))
            .ReturnsAsync(CreateLanguages().ToList());
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        _distributedCache.Setup(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(), CancellationToken.None))
            .Returns(redisWrite.Task);
        var provider = new LanguageCatalogProvider(_cache.Object, NullLogger<LanguageCatalogProvider>.Instance,
            Options.Create(_options), _distributedCache.Object, publisher.Object);

        var refresh = provider.RefreshAsync(_repository.Object, CancellationToken.None);
        publisher.VerifyNoOtherCalls();
        redisWrite.SetResult();
        await refresh.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        publisher.Verify(value => value.PublishAsync(LanguageCatalogChanged.ExchangeName,
            It.IsAny<LanguageCatalogChanged>(), CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task RefreshAsync_WhenRedisFails_RepairsFromFreshRepositoryAndNotifies()
    {
        using var request = new CancellationTokenSource();
        var published = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var publisher = new Mock<INotificationPublisher>();
        var freshRepository = new Mock<ILanguageRepository>();
        var freshLanguages = CreateLanguages().Take(1).ToList();
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, request.Token))
            .ReturnsAsync(CreateLanguages().ToList());
        freshRepository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(freshLanguages);
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        _distributedCache.SetupSequence(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Redis unavailable"))
            .Returns(Task.CompletedTask);
        publisher.Setup(value => value.PublishAsync(LanguageCatalogChanged.ExchangeName,
                It.IsAny<LanguageCatalogChanged>(), It.IsAny<CancellationToken>()))
            .Callback<string, LanguageCatalogChanged, CancellationToken>((_, _, token) =>
            {
                Assert.NotEqual(request.Token, token);
                published.TrySetResult();
            })
            .Returns(Task.CompletedTask);
        var options = Options.Create(_options);
        await using var services = new ServiceCollection()
            .AddScoped<ILanguageRepository>(_ => freshRepository.Object)
            .AddScoped(_ => new LanguageCatalogProvider(_cache.Object, NullLogger<LanguageCatalogProvider>.Instance,
                options, _distributedCache.Object, publisher.Object))
            .BuildServiceProvider();
        using var worker = new RepairWorker<LanguageCatalogProvider>(services.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<RepairWorker<LanguageCatalogProvider>>.Instance);
        var provider = new LanguageCatalogProvider(_cache.Object, NullLogger<LanguageCatalogProvider>.Instance,
            options, _distributedCache.Object, publisher.Object, worker);

        await provider.RefreshAsync(_repository.Object, request.Token);
        publisher.VerifyNoOtherCalls();
        request.Cancel();

        await worker.StartAsync(CancellationToken.None);
        try
        {
            await published.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
            freshRepository.Verify(repository => repository.GetAllAsync<LanguageResponse>(
                null, It.IsAny<CancellationToken>()), Times.Once);
            _distributedCache.Verify(cache => cache.SetAsync(_options.RedisLanguageKey,
                It.Is<byte[]>(bytes => bytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(freshLanguages))),
                It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Once);
        }
        finally
        {
            await worker.StopAsync(CancellationToken.None);
        }
    }

    // Verifies that refresh publishes the repository projection in its original order.
    [Fact]
    public async Task RefreshAsync_PublishesRepositorySnapshot()
    {
        using var cancellation = new CancellationTokenSource();
        var languages = CreateLanguages();
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, cancellation.Token))
            .ReturnsAsync(languages.ToList());
        var capture = CapturePublication(cancellation.Token);

        await _provider.RefreshAsync(_repository.Object, cancellation.Token);

        _repository.Verify(repository => repository.GetAllAsync<LanguageResponse>(null, cancellation.Token), Times.Once);
        AssertPublication(languages, cancellation.Token, capture());
    }

    // Verifies that a failed repository read leaves both caches untouched.
    [Fact]
    public async Task RefreshAsync_WhenRepositoryFails_DoesNotPublish()
    {
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("Reference database unavailable"));

        await _provider.RefreshAsync(_repository.Object, CancellationToken.None);

        _repository.Verify(repository => repository.GetAllAsync<LanguageResponse>(null, CancellationToken.None), Times.Once);
        _cache.VerifyNoOtherCalls();
        _distributedCache.VerifyNoOtherCalls();
    }

    #endregion

    #region LoadOnMissAsync

    // Verifies that both cache layers receive the same snapshot and Redis uses the configured TTL.
    [Fact]
    public async Task LoadOnMissAsync_PublishesLocalAndDistributedSnapshots()
    {
        using var cancellation = new CancellationTokenSource();
        var languages = CreateLanguages();
        var capture = CapturePublication(cancellation.Token);

        SetupColdRead(languages, cancellation.Token);
        Assert.Equal(languages, await _provider.LoadOnMissAsync(_repository.Object, cancellation.Token));

        AssertPublication(languages, cancellation.Token, capture());
    }

    // Verifies that a Redis outage still leaves the snapshot available locally.
    [Fact]
    public async Task LoadOnMissAsync_WhenRedisFails_KeepsLocalSnapshot()
    {
        var languages = CreateLanguages();
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        _distributedCache.Setup(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(), CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("Redis unavailable"));

        SetupColdRead(languages, CancellationToken.None);
        Assert.Equal(languages, await _provider.LoadOnMissAsync(_repository.Object, CancellationToken.None));

        _cache.Verify(cache => cache.CacheLocally(
            It.Is<IReadOnlyList<LanguageResponse>>(snapshot => snapshot.SequenceEqual(languages))), Times.Once);
        _distributedCache.Verify(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
            It.IsAny<DistributedCacheEntryOptions>(), CancellationToken.None), Times.Once);
    }

    #endregion

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RefreshAsync_LeavesRedisWithNewerSnapshotAfterOverlappingWrites(bool olderOperationIsColdLoad)
    {
        var coldWrite = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var coldWriteStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var oldSnapshot = CreateLanguages();
        var newSnapshot = oldSnapshot.Take(1).ToList();
        var refreshRepository = new Mock<ILanguageRepository>();
        refreshRepository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, CancellationToken.None))
            .ReturnsAsync(newSnapshot);
        SetupColdRead(oldSnapshot, CancellationToken.None);
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        LanguageResponse[]? storedSnapshot = null;
        var writes = 0;
        _distributedCache.Setup(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(), CancellationToken.None))
            .Returns(async (string _, byte[] bytes, DistributedCacheEntryOptions _, CancellationToken _) =>
            {
                if (Interlocked.Increment(ref writes) == 1)
                {
                    coldWriteStarted.SetResult();
                    await coldWrite.Task;
                }
                storedSnapshot = JsonSerializer.Deserialize<LanguageResponse[]>(bytes);
            });

        Task olderOperation = olderOperationIsColdLoad
            ? _provider.LoadOnMissAsync(_repository.Object, CancellationToken.None)
            : _provider.RefreshAsync(_repository.Object, CancellationToken.None);
        await coldWriteStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        var refresh = _provider.RefreshAsync(refreshRepository.Object, CancellationToken.None);
        try
        {
            refreshRepository.VerifyNoOtherCalls();
        }
        finally
        {
            coldWrite.TrySetResult();
        }

        await Task.WhenAll(olderOperation, refresh).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.Equal(2, writes);
        Assert.Equal(newSnapshot, storedSnapshot);
    }

    private void SetupColdRead(LanguageResponse[] languages, CancellationToken cancellationToken)
    {
        _cache.Setup(cache => cache.GetFromMemoryOrDistributedCacheAsync(cancellationToken))
            .ReturnsAsync((IReadOnlyList<LanguageResponse>?)null);
        _repository.Setup(repository => repository.GetAllAsync<LanguageResponse>(null, cancellationToken))
            .ReturnsAsync(languages.ToList());
    }

    private Func<byte[]?> CapturePublication(CancellationToken cancellationToken)
    {
        byte[]? published = null;
        _cache.Setup(cache => cache.CacheLocally(It.IsAny<IReadOnlyList<LanguageResponse>>()));
        _distributedCache.Setup(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
                It.IsAny<DistributedCacheEntryOptions>(), cancellationToken))
            .Callback<string, byte[], DistributedCacheEntryOptions, CancellationToken>(
                (_, snapshot, _, _) => published = snapshot)
            .Returns(Task.CompletedTask);
        return () => published;
    }

    private void AssertPublication(LanguageResponse[] languages, CancellationToken cancellationToken, byte[]? published)
    {
        Assert.NotNull(published);
        Assert.Equal(languages, JsonSerializer.Deserialize<LanguageResponse[]>(published));
        _cache.Verify(cache => cache.CacheLocally(
            It.Is<IReadOnlyList<LanguageResponse>>(snapshot => snapshot.SequenceEqual(languages))), Times.Once);
        _distributedCache.Verify(cache => cache.SetAsync(_options.RedisLanguageKey, It.IsAny<byte[]>(),
            It.Is<DistributedCacheEntryOptions>(options => options.AbsoluteExpirationRelativeToNow == _options.RedisCacheTtl),
            cancellationToken), Times.Once);
    }

    private static LanguageResponse[] CreateLanguages() =>
    [
        new() { Id = "fr", EnglishName = "French", NativeName = "Français" },
        new() { Id = "en", EnglishName = "English", NativeName = "English" }
    ];
}
