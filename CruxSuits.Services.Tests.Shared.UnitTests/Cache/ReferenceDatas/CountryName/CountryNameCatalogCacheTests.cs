using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.Cache.ReferenceDatas.CountryName;

public sealed class CountryNameCatalogCacheTests
{
    private const string CacheKey = "cruxsuits:refdata:v1:country-names";

    [Fact]
    public async Task GetAsync_WhenRedisContainsSnapshot_CachesCountryNamesInMemory()
    {
        var countryNames = CreateCountryNames();
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>()))
            .ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(countryNames));
        using var memory = new MemoryCache(new MemoryCacheOptions());
        var handler = new CountryNameEndpointHandler();
        var cache = CreateCache(redis.Object, memory, handler);

        var first = await cache.GetAsync(TestContext.Current.CancellationToken);
        var second = await cache.GetAsync(TestContext.Current.CancellationToken);

        var item = Assert.Single(first!);
        Assert.Equal("en", item.LanguageId);
        Assert.Equal("English", item.LanguageName);
        Assert.Equal("US", item.CountryId);
        Assert.Equal("United States", item.Name);
        Assert.Equal("American", item.Nationality);
        Assert.Same(first, second);
        Assert.Equal(0, handler.CountryNameRequests);
        redis.Verify(value => value.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_WhenRedisMisses_FetchesCountryNamesFromEndpoint()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(cache => cache.GetAsync(CacheKey, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        using var memory = new MemoryCache(new MemoryCacheOptions());
        using var handler = new CountryNameEndpointHandler();
        var cache = CreateCache(redis.Object, memory, handler);

        var result = await cache.GetAsync(TestContext.Current.CancellationToken);

        var item = Assert.Single(result!);
        Assert.Equal("US", item.CountryId);
        Assert.Equal("United States", item.Name);
        Assert.Equal(1, handler.CountryNameRequests);
        Assert.True(cache.TryGetFromMemory(out var cached));
        Assert.Same(result, cached);
        redis.Verify(value => value.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_WhenRedisMisses_UsesCountryNameKeyAndDoesNotReplaceLanguageSnapshot()
    {
        var redis = new Mock<IDistributedCache>(MockBehavior.Strict);
        redis.Setup(cache => cache.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);
        using var memory = new MemoryCache(new MemoryCacheOptions());
        using var handler = new CountryNameEndpointHandler();
        var cache = CreateCache(redis.Object, memory, handler);
        var languageSnapshot = new[] { new CruxSuits.Shared.DTOs.ReferenceDatas.Language.LanguageResponse { Id = "fr" } };
        memory.Set("cruxsuits:refdata:v1:languages", languageSnapshot);

        await cache.GetAsync(TestContext.Current.CancellationToken);

        Assert.True(memory.TryGetValue("cruxsuits:refdata:v1:languages", out var cachedLanguage));
        Assert.Same(languageSnapshot, cachedLanguage);
        redis.Verify(value => value.GetAsync(CacheKey, It.IsAny<CancellationToken>()), Times.Once);
        redis.Verify(value => value.GetAsync("cruxsuits:refdata:v1:languages", It.IsAny<CancellationToken>()), Times.Never);
    }

    private static CountryNameCatalogCache CreateCache(IDistributedCache redis, IMemoryCache memory, HttpMessageHandler handler)
    {
        var factory = new Mock<IHttpClientFactory>(MockBehavior.Strict);
        factory.Setup(value => value.CreateClient(CountryNameCatalogCache.EndpointClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        factory.Setup(value => value.CreateClient(IdentityClient.TokenClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        var configuration = CreateConfiguration();
        return new CountryNameCatalogCache(memory, redis, factory.Object,
            NullLogger<CountryNameCatalogCache>.Instance, configuration, new IdentityClient(factory.Object, configuration));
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

    private static CountryNameResponse[] CreateCountryNames() =>
    [
        new CountryNameResponse
        {
            LanguageId = "en",
            LanguageName = "English",
            CountryId = "US",
            Name = "United States",
            Nationality = "American"
        }
    ];

    private sealed class CountryNameEndpointHandler : HttpMessageHandler
    {
        public int CountryNameRequests { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Post)
            {
                Assert.Equal("https://identity.test/connect/token", request.RequestUri?.AbsoluteUri);
                var form = await request.Content!.ReadAsStringAsync(cancellationToken);
                Assert.Contains("grant_type=client_credentials", form);
                Assert.Contains("scope=reference-data.api", form);
                Assert.Contains("client_id=persons-service", form);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(new { access_token = "service-token" })
                };
            }

            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://reference.test/api/v1/CountryNames", request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer service-token", request.Headers.Authorization?.ToString());
            CountryNameRequests++;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(CreateCountryNames())
            };
        }
    }
}
