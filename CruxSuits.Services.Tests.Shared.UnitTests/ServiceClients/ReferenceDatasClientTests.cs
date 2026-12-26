using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Moq;
using Microsoft.Extensions.Configuration;
using System.Net;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.ServiceClients;

public sealed class ReferenceDatasClientTests
{
    #region Lookups

    [Fact]
    public async Task GetLanguagesAsync_WhenCatalogIsProvided_ReturnsCachedLanguagesWithoutHttp()
    {
        var languages = new[] { new LanguageResponse { Id = "en", EnglishName = "English", NativeName = "English" } };
        var catalog = new Mock<ILanguageCatalogCache>(MockBehavior.Strict);
        var token = TestContext.Current.CancellationToken;
        catalog.Setup(value => value.GetAsync(token)).ReturnsAsync(languages);
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, languageCatalog: catalog.Object);

        var result = await client.GetLanguagesAsync(token);

        Assert.Same(languages, result);
        Assert.Equal("en", Assert.Single(result!).Id);
        Assert.Equal(0, handler.RequestCount);
        catalog.Verify(value => value.GetAsync(token), Times.Once);
        catalog.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetLanguagesAsync_WhenCatalogReturnsEnumerable_MaterializesIt()
    {
        static IEnumerable<LanguageResponse> Languages()
        {
            yield return new LanguageResponse { Id = "fr" };
        }

        var catalog = new Mock<ILanguageCatalogCache>(MockBehavior.Strict);
        catalog.Setup(value => value.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Languages());
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, languageCatalog: catalog.Object);

        var result = await client.GetLanguagesAsync(TestContext.Current.CancellationToken);

        Assert.Equal("fr", Assert.Single(result!).Id);
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact]
    public async Task GetLanguagesAsync_WhenCatalogCancels_PropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var catalog = new Mock<ILanguageCatalogCache>(MockBehavior.Strict);
        catalog.Setup(value => value.GetAsync(cancellation.Token))
            .Returns(Task.FromCanceled<IEnumerable<LanguageResponse>>(cancellation.Token));
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, languageCatalog: catalog.Object);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetLanguagesAsync(cancellation.Token));
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact]
    public async Task GetLanguagesAsync_WhenCatalogFails_PropagatesFailure()
    {
        var failure = new InvalidOperationException("Catalog unavailable");
        var catalog = new Mock<ILanguageCatalogCache>(MockBehavior.Strict);
        catalog.Setup(value => value.GetAsync(It.IsAny<CancellationToken>())).ThrowsAsync(failure);
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, languageCatalog: catalog.Object);

        Assert.Same(failure, await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.GetLanguagesAsync(TestContext.Current.CancellationToken)));
        Assert.Equal(0, handler.RequestCount);
    }

    [Fact]
    public async Task GetLanguagesAsync_WithoutCatalog_ReturnsEmptyWithoutHttp()
    {
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler);

        var result = await client.GetLanguagesAsync(TestContext.Current.CancellationToken);

        Assert.Empty(result!);
        Assert.Equal(0, handler.RequestCount);
    }

    // Contract check: verifies the country request uses the configured URL and a scoped service token.
    [Theory]
    [InlineData(HttpStatusCode.OK, true)]
    [InlineData(HttpStatusCode.NotFound, false)]
    public async Task CountryExistsAsync_ReturnsWhetherCountryWasFound(HttpStatusCode status, bool expected)
    {
        using var handler = new LookupHandler(status, request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://reference.test/gateway/api/v1/Countries/TN/exists", request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer", request.Headers.Authorization?.Scheme);
            Assert.Equal("service-token", request.Headers.Authorization?.Parameter);
        });
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler);

        Assert.Equal(expected, await client.CountryExistsAsync("TN", CancellationToken.None));
        Assert.Equal(2, handler.RequestCount);
    }

    // Contract check: verifies the locality lookup calls the existence endpoint and forwards the bearer token.
    [Theory]
    [InlineData(HttpStatusCode.OK, true)]
    [InlineData(HttpStatusCode.NotFound, false)]
    public async Task LocalityExistsAsync_ReturnsWhetherLocalityWasFound(HttpStatusCode status, bool expected)
    {
        using var handler = new LookupHandler(status, request =>
        {
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("https://reference.test/gateway/api/v1/Localities/TN-QXB-ABCD/exists",
                request.RequestUri?.AbsoluteUri);
            Assert.Equal("Bearer service-token", request.Headers.Authorization?.ToString());
        });
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler);

        Assert.Equal(expected, await client.LocalityExistsAsync("TN-QXB-ABCD", CancellationToken.None));
        Assert.Equal(2, handler.RequestCount);
    }

    #endregion

    #region FailedLookups

    // Failure case: verifies an upstream error propagates with its HTTP status.
    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task CountryExistsAsync_WhenUpstreamReturnsUnexpectedStatus_Throws(HttpStatusCode status)
    {
        using var handler = new LookupHandler(status);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler);

        var exception = await Assert.ThrowsAsync<HttpRequestException>(
            () => client.CountryExistsAsync("TN", CancellationToken.None));

        Assert.Equal(status, exception.StatusCode);
        Assert.Equal(2, handler.RequestCount);
    }

    // Failure case: verifies an invalid upstream URL prevents authentication and lookup requests.
    [Theory]
    [InlineData(null)]
    [InlineData("http://reference.test")]
    [InlineData("https://reference.test?query=1")]
    public async Task CountryExistsAsync_WhenBaseUrlIsInvalid_ThrowsWithoutSending(string? baseUrl)
    {
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, baseUrl);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.CountryExistsAsync("TN", CancellationToken.None));
        Assert.Equal(0, handler.RequestCount);
    }

    // Failure case: verifies client-credentials lookups require configured service credentials.
    [Theory]
    [InlineData(null, "test-secret")]
    [InlineData("persons-service", null)]
    public async Task CountryExistsAsync_WhenServiceCredentialsAreMissing_ThrowsWithoutSending(string? clientId, string? clientSecret)
    {
        using var handler = new LookupHandler(HttpStatusCode.OK);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient, handler, clientId: clientId, clientSecret: clientSecret);

        await Assert.ThrowsAsync<InvalidOperationException>(() => client.CountryExistsAsync("TN", CancellationToken.None));
        Assert.Equal(0, handler.RequestCount);
    }

    #endregion

    private static ReferenceDatasClient CreateClient(
        HttpClient httpClient,
        HttpMessageHandler handler,
        string? baseUrl = "https://reference.test/gateway",
        string? clientId = "persons-service",
        string? clientSecret = "test-secret",
        string? tokenEndpoint = "https://identity.test/identity/connect/token",
        ILanguageCatalogCache? languageCatalog = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ReferenceDatas:BaseUrl"] = baseUrl,
                ["Identity:TokenEndpoint"] = tokenEndpoint,
                ["ServiceClient:ClientId"] = clientId,
                ["ServiceClient:ClientSecret"] = clientSecret
            })
            .Build();
        var factory = new Mock<IHttpClientFactory>(MockBehavior.Strict);
        factory.Setup(value => value.CreateClient(IdentityClient.TokenClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        return new ReferenceDatasClient(httpClient, configuration, languageCatalog!, new IdentityClient(factory.Object, configuration));
    }

    private sealed class LookupHandler(HttpStatusCode status, Action<HttpRequestMessage>? inspect = null) : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestCount++;
            if (request.Method == HttpMethod.Post)
            {
                Assert.Equal("https://identity.test/identity/connect/token", request.RequestUri?.AbsoluteUri);
                Assert.Equal("application/x-www-form-urlencoded", request.Content?.Headers.ContentType?.MediaType);
                var form = await request.Content!.ReadAsStringAsync(cancellationToken);
                Assert.Contains("grant_type=client_credentials", form);
                Assert.Contains("client_id=persons-service", form);
                Assert.Contains("client_secret=test-secret", form);
                Assert.Contains("scope=reference-data.api", form);
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"access_token\":\"service-token\",\"token_type\":\"Bearer\"}")
                };
            }

            inspect?.Invoke(request);
            return new HttpResponseMessage(status) { Content = new StringContent("true") };
        }
    }
}
