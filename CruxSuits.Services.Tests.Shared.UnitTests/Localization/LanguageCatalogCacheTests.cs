using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.Localization;

public sealed class LanguageCatalogCacheTests
{
    private const string CacheKey = "cruxsuits:refdata:v1:languages";

    #region GetAsync

    [Fact]
    public async Task GetAsync_WhenInvalidatedDuringRedisRead_DiscardsStaleSnapshot()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var staleRead = new TaskCompletionSource<byte[]?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.SetupSequence(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .Returns(() =>
            {
                started.SetResult();
                return staleRead.Task;
            })
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("fr")));
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(redis.Object, memory);

        var pending = cache.GetAsync(TestContext.Current.CancellationToken);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        cache.InvalidateLocal();
        staleRead.SetResult(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("en")));

        var result = await pending.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
        Assert.Equal("fr", Assert.Single(result!).Id);
        Assert.Same(result, cache.GetFromMemory());
        redis.Verify(value => value.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    // Success case: verifies a Redis snapshot is cached in local memory and reused;
    // A pass confirms warm requests avoid repeated Redis reads;
    // Failure signals the L1 cache is bypassed.
    [Fact]
    public async Task GetAsync_WhenRedisContainsSnapshot_CachesItInMemory()
    {
        var languages = CreateLanguages("en", "fr");
        var distributedCache = new Mock<IDistributedCache>();
        distributedCache.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(languages));
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(distributedCache.Object, memoryCache);

        var firstResult = await cache.GetAsync(TestContext.Current.CancellationToken);
        var secondResult = await cache.GetAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new[] { "en", "fr" }, firstResult!.Select(language => language.Id));
        Assert.Same(firstResult, secondResult);
        distributedCache.Verify(service => service.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
    }

    // Cache-miss case: verifies GetAsync reports an empty shared cache;
    // A pass lets the ReferenceData provider load the catalog from its repository;
    // Failure means a normal miss is confused with stale data.
    [Fact]
    public async Task GetAsync_WhenRedisMisses_ReturnsNull()
    {
        var distributedCache = new Mock<IDistributedCache>();
        distributedCache.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(distributedCache.Object, memoryCache);

        var result = await cache.GetAsync(TestContext.Current.CancellationToken);

        Assert.Null(result);
    }

    // Failure case: verifies a cold Redis outage does not prevent fallback to the configured default;
    // A pass confirms the cache reports no catalog when neither Redis nor a local snapshot is available;
    // Failure signals a cold cache exception leaks into request handling.
    [Fact]
    public async Task GetAsync_WhenRedisFailsWithoutSnapshot_ReturnsNull()
    {
        var distributedCache = new Mock<IDistributedCache>();
        distributedCache.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Redis unavailable"));
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(distributedCache.Object, memoryCache);

        var result = await cache.GetAsync(TestContext.Current.CancellationToken);

        Assert.Null(result);
    }

    #endregion

    #region CacheLocally

    [Fact]
    public async Task GetAsync_WhenLocalSnapshotExpires_ReadsCurrentRedisSnapshot()
    {
        var ttl = TimeSpan.FromMinutes(2);
        var clock = new Mock<ISystemClock>();
        var startedAt = DateTimeOffset.UtcNow;
        var now = startedAt;
        clock.SetupGet(value => value.UtcNow).Returns(() => now);
        using var memoryCache = new MemoryCache(new MemoryCacheOptions { Clock = clock.Object });
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(value => value.GetAsync(CacheKey, CancellationToken.None))
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("fr")));
        var cache = CreateCache(redis.Object, memoryCache, ttl);
        var original = CreateLanguages("en");
        cache.CacheLocally(original);

        now = startedAt + ttl - TimeSpan.FromSeconds(1);
        Assert.Same(original, await cache.GetAsync(TestContext.Current.CancellationToken));
        redis.Verify(value => value.GetAsync(CacheKey, CancellationToken.None), Times.Never);

        now = startedAt + ttl + TimeSpan.FromSeconds(1);
        var current = await cache.GetAsync(CancellationToken.None);

        Assert.Equal("fr", Assert.Single(current!).Id);
        Assert.Same(current, cache.GetFromMemory());
        redis.Verify(value => value.GetAsync(CacheKey, CancellationToken.None), Times.Once);
    }

    // Verifies an explicit local cache write does not access Redis.
    [Fact]
    public async Task CacheLocally_WarmsMemoryWithoutAccessingRedis()
    {
        var languages = CreateLanguages("en", "de");
        var distributedCache = new Mock<IDistributedCache>(MockBehavior.Strict);
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(distributedCache.Object, memoryCache);

        cache.CacheLocally(languages);

        Assert.Same(languages, cache.GetFromMemory());
        Assert.Same(languages, await cache.GetAsync(TestContext.Current.CancellationToken));
    }

    // Verifies a zero local cache lifetime disables local storage.
    [Fact]
    public void CacheLocally_WithZeroTtl_DoesNotStoreSnapshot()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(Mock.Of<IDistributedCache>(), memoryCache, TimeSpan.Zero);

        cache.CacheLocally(CreateLanguages("en", "fr"));

        Assert.Null(cache.GetFromMemory());
    }

    #endregion

    #region Endpoint fallback

    // Verifies a cache miss fetches the catalog with a service token.
    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(false, "null")]
    public async Task GetAsync_WhenRedisHasNoSnapshot_FetchesLanguagesFromEndpoint(bool redisFails, string? snapshot)
    {
        var distributedCache = new Mock<IDistributedCache>(MockBehavior.Strict);
        var redisRead = distributedCache.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()));
        if (redisFails)
            redisRead.ThrowsAsync(new InvalidOperationException("Redis unavailable"));
        else
            redisRead.ReturnsAsync(snapshot is null ? null : System.Text.Encoding.UTF8.GetBytes(snapshot));

        using var handler = new LanguageEndpointHandler();
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateEndpointCache(distributedCache.Object, memoryCache, handler);

        var result = await cache.GetAsync(TestContext.Current.CancellationToken);

        Assert.Equal(["en", "fr"], result!.Select(language => language.Id));
        Assert.Equal(1, handler.LanguageRequests);
        Assert.False(memoryCache.TryGetValue(CacheKey, out _));
    }

    [Fact]
    public async Task GetAsync_WhenRedisContainsEmptyArray_SkipsEndpoint()
    {
        var redis = new Mock<IDistributedCache>();
        redis.Setup(value => value.GetAsync(CacheKey, CancellationToken.None)).ReturnsAsync("[]"u8.ToArray());
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        using var handler = new LanguageEndpointHandler();
        var cache = CreateEndpointCache(redis.Object, memoryCache, handler);

        var result = await cache.GetAsync(CancellationToken.None);

        Assert.Empty(result!);
        Assert.Same(result, cache.GetFromMemory());
        Assert.Equal(0, handler.LanguageRequests);
    }

    [Fact]
    public async Task GetAsync_WhenEndpointReturnsServiceUnavailable_ReturnsNull()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        using var handler = new LanguageEndpointHandler(HttpStatusCode.ServiceUnavailable);
        var cache = CreateEndpointCache(Mock.Of<IDistributedCache>(), memoryCache, handler);

        Assert.Null(await cache.GetAsync(TestContext.Current.CancellationToken));
        Assert.Equal(1, handler.LanguageRequests);
        Assert.Null(cache.GetFromMemory());
    }

    [Fact]
    public async Task GetAsync_WhenCallerCancelsDuringEndpointRequest_PropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        using var handler = new LanguageEndpointHandler(cancelRequest: cancellation.Cancel);
        var cache = CreateEndpointCache(Mock.Of<IDistributedCache>(), memoryCache, handler);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => cache.GetAsync(cancellation.Token));
        Assert.Equal(1, handler.LanguageRequests);
        Assert.Null(cache.GetFromMemory());
    }

    #endregion

    private static LanguageCatalogCache CreateEndpointCache(
        IDistributedCache distributedCache, IMemoryCache memoryCache, HttpMessageHandler handler)
    {
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(value => value.CreateClient(LanguageCatalogCache.EndpointClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false)
            {
                BaseAddress = new Uri("https://reference.test/")
            });
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:TokenEndpoint"] = "https://identity.test/connect/token",
                ["ServiceClient:ClientId"] = "persons-service",
                ["ServiceClient:ClientSecret"] = "test-secret"
            })
            .Build();
        return new LanguageCatalogCache(distributedCache, memoryCache,
            Options.Create(new LanguageCatalogCacheOptions()), NullLogger<LanguageCatalogCache>.Instance,
            factory.Object, configuration);

    }

    private sealed class LanguageEndpointHandler(HttpStatusCode status = HttpStatusCode.OK, Action? cancelRequest = null) : HttpMessageHandler
    {
        public int LanguageRequests { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Post)
            {
                Assert.Equal("https://identity.test/connect/token", request.RequestUri?.AbsoluteUri);
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(new { access_token = "service-token" })
                });
            }

            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://reference.test/api/v1/Languages", request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer service-token", request.Headers.Authorization?.ToString());
            LanguageRequests++;
            cancelRequest?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(status)
            {
                Content = JsonContent.Create(CreateLanguages("en", "fr"))
            });
        }
    }

    #region TestHelpers

    private static LanguageCatalogCache CreateCache(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        TimeSpan? localCacheTtl = null) =>
        new(
            distributedCache,
            memoryCache,
            Options.Create(new LanguageCatalogCacheOptions
            {
                LocalCacheTtl = localCacheTtl ?? TimeSpan.FromMinutes(2)
            }),
            NullLogger<LanguageCatalogCache>.Instance);

    private static IReadOnlyList<LanguageResponse> CreateLanguages(params string[] ids) =>
        ids.Select(id => new LanguageResponse
        {
            Id = id,
            EnglishName = id,
            NativeName = id,
            IsRightToLeft = false
        }).ToArray();

    #endregion
}
