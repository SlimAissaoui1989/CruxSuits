using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.ServiceClients;
using Moq;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.Cache.ReferenceDatas.Language;

public sealed class LanguageCatalogCacheTests
{
    private const string CacheKey = "cruxsuits:refdata:v1:languages";

    #region GetAsync

    [Fact]
    public async Task GetAsync_ConcurrentColdReadsShareRedisSnapshot()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<byte[]?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>())).Returns(() => { started.TrySetResult(); return release.Task; });
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(redis.Object, memory);
        var token = TestContext.Current.CancellationToken;
        var first = cache.GetAsync(token);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5), token);
        var second = cache.GetAsync(token);
        release.SetResult(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("en")));
        var results = await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(5), token);
        Assert.Same(results[0], results[1]);
        Assert.Equal("en", Assert.Single(results[0]).Id);
        redis.Verify(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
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

    [Fact]
    public async Task ReadFromRedisAsync_WhenRedisMisses_ReturnsNull()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var result = await CreateCache(redis.Object, memory).ReadFromRedisAsync(TestContext.Current.CancellationToken);
        Assert.Null(result);
        Assert.False(CreateCache(redis.Object, memory).TryGetFromMemory(out _));
        redis.Verify(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ReadFromRedisAsync_WhenRedisFailsWithoutSnapshot_ReturnsNull()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("Redis unavailable"));
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var result = await CreateCache(redis.Object, memory).ReadFromRedisAsync(TestContext.Current.CancellationToken);
        Assert.Null(result);
        Assert.False(CreateCache(redis.Object, memory).TryGetFromMemory(out _));
        redis.Verify(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }
    #endregion

    #region Memory cache

    [Fact]
    public async Task GetAsync_WhenLocalSnapshotExpires_ReadsCurrentRedisSnapshot()
    {
        var ttl = TimeSpan.FromMinutes(2);
        var clock = new Mock<ISystemClock>();
        var startedAt = DateTimeOffset.UtcNow;
        var now = startedAt;
        clock.SetupGet(value => value.UtcNow).Returns(() => now);
        using var memory = new MemoryCache(new MemoryCacheOptions { Clock = clock.Object });
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.SetupSequence(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("en")))
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("fr")));
        var cache = CreateCache(redis.Object, memory, ttl);
        var first = await cache.ReadFromRedisAsync(TestContext.Current.CancellationToken);
        Assert.Equal("en", Assert.Single(first!).Id);
        now = startedAt + ttl - TimeSpan.FromSeconds(1);
        Assert.True(cache.TryGetFromMemory(out var warm));
        Assert.Equal("en", Assert.Single(warm).Id);
        now = startedAt + ttl + TimeSpan.FromSeconds(1);
        var current = await cache.ReadFromRedisAsync(TestContext.Current.CancellationToken);
        Assert.Equal("fr", Assert.Single(current!).Id);
        Assert.True(cache.TryGetFromMemory(out var updated));
        Assert.Equal("fr", Assert.Single(updated).Id);
        redis.Verify(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Exactly(2));
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public void MemoryHit_AvoidsRedis()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(redis.Object, memory);
        var languages = CreateLanguages("en", "de");
        memory.Set(CacheKey, languages);
        Assert.True(cache.TryGetFromMemory(out var snapshot));
        Assert.Same(languages, snapshot);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ReadFromRedisAsync_WithZeroTtl_DoesNotStoreSnapshot()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>())).ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(CreateLanguages("en", "fr")));
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var cache = CreateCache(redis.Object, memory, TimeSpan.Zero);
        Assert.NotNull(await cache.ReadFromRedisAsync(TestContext.Current.CancellationToken));
        Assert.False(cache.TryGetFromMemory(out _));
        redis.Verify(c => c.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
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
        Assert.True(cache.TryGetFromMemory(out var cached));
        Assert.Same(result, cached);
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
        Assert.True(cache.TryGetFromMemory(out var cached));
        Assert.Same(result, cached);
        Assert.Equal(0, handler.LanguageRequests);
    }

    [Fact]
    public async Task GetAsync_WhenEndpointReturnsServiceUnavailable_ThrowsHttpRequestException()
    {
        using var memoryCache = new MemoryCache(new MemoryCacheOptions());
        using var handler = new LanguageEndpointHandler(HttpStatusCode.ServiceUnavailable);
        var cache = CreateEndpointCache(Mock.Of<IDistributedCache>(), memoryCache, handler);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() => cache.GetAsync(TestContext.Current.CancellationToken));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, exception.StatusCode);
        Assert.Equal(1, handler.LanguageRequests);
        Assert.False(cache.TryGetFromMemory(out _));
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
        Assert.False(cache.TryGetFromMemory(out _));
    }

    #endregion

    private static LanguageCatalogCache CreateEndpointCache(
        IDistributedCache distributedCache, IMemoryCache memoryCache, HttpMessageHandler handler)
    {
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(value => value.CreateClient(LanguageCatalogCache.EndpointClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        factory.Setup(value => value.CreateClient(IdentityClient.TokenClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        var configuration = CreateConfiguration();
        return new LanguageCatalogCache(memoryCache, distributedCache, factory.Object,
            NullLogger<LanguageCatalogCache>.Instance, configuration, new IdentityClient(factory.Object, configuration));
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

    private static CatalogConsumer<LanguageResponse> CreateCache(
        IDistributedCache distributedCache,
        IMemoryCache memoryCache,
        TimeSpan? localCacheTtl = null)
    {
        var client = new HttpClient(new FailIfCalledHandler());
        var cache = new CatalogConsumer<LanguageResponse>(memoryCache, distributedCache, CacheKey,
            localCacheTtl ?? TimeSpan.FromMinutes(2), NullLogger.Instance, client, Mock.Of<IIdentityClient>(), "reference-data.api")
        {
            Endpoint = new Uri("https://reference.test/api/v1/Languages")
        };
        return cache;
    }

    private static IConfiguration CreateConfiguration() => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ReferenceDatas:BaseUrl"] = "https://reference.test/",
            ["Identity:TokenEndpoint"] = "https://identity.test/connect/token",
            ["ServiceClient:ClientId"] = "persons-service",
            ["ServiceClient:ClientSecret"] = "test-secret"
        })
        .Build();

    private sealed class FailIfCalledHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Unexpected HTTP request.");
    }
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








