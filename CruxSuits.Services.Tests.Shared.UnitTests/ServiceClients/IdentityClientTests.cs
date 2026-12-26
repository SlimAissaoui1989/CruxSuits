using System.Net;
using CruxSuits.Services.Shared.ServiceClients;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.ServiceClients;

public sealed class IdentityClientTests
{
    [Fact]
    public async Task GetServiceAccessTokenAsync_SendsCredentialsAndRequestedScope()
    {
        using var handler = new TokenHandler(HttpStatusCode.OK, """{"access_token":"service-token"}""");
        var client = CreateClient(handler);

        var token = await client.GetServiceAccessTokenAsync("other.api", TestContext.Current.CancellationToken);

        Assert.Equal("service-token", token);
        Assert.Equal("grant_type=client_credentials&client_id=persons-service&client_secret=test-secret&scope=other.api", handler.Form);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://identity.test/token")]
    [InlineData("https://identity.test/token?query=1")]
    public async Task GetServiceAccessTokenAsync_InvalidEndpoint_ThrowsWithoutSending(string? endpoint)
    {
        using var handler = new TokenHandler(HttpStatusCode.OK, """{"access_token":"service-token"}""");
        var client = CreateClient(handler, endpoint);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetServiceAccessTokenAsync("other.api", TestContext.Current.CancellationToken));
        Assert.Null(handler.Form);
    }

    [Fact]
    public async Task GetServiceAccessTokenAsync_IdentityFails_PropagatesStatus()
    {
        using var handler = new TokenHandler(HttpStatusCode.Unauthorized, "{}");
        var client = CreateClient(handler);

        var error = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.GetServiceAccessTokenAsync("other.api", TestContext.Current.CancellationToken));
        Assert.Equal(HttpStatusCode.Unauthorized, error.StatusCode);
    }

    [Fact]
    public async Task GetServiceAccessTokenAsync_MissingToken_Throws()
    {
        using var handler = new TokenHandler(HttpStatusCode.OK, "{}");
        var client = CreateClient(handler);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GetServiceAccessTokenAsync("other.api", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetServiceAccessTokenAsync_Canceled_PropagatesCancellation()
    {
        using var handler = new TokenHandler(HttpStatusCode.OK, """{"access_token":"service-token"}""");
        var client = CreateClient(handler);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.GetServiceAccessTokenAsync("other.api", cancellation.Token));
    }

    private static IdentityClient CreateClient(HttpMessageHandler handler, string? endpoint = "https://identity.test/token")
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Identity:TokenEndpoint"] = endpoint,
            ["ServiceClient:ClientId"] = "persons-service",
            ["ServiceClient:ClientSecret"] = "test-secret"
        }).Build();
        var factory = new Mock<IHttpClientFactory>(MockBehavior.Strict);
        factory.Setup(value => value.CreateClient(IdentityClient.TokenClientName))
            .Returns(() => new HttpClient(handler, disposeHandler: false));
        return new IdentityClient(factory.Object, configuration);
    }

    private sealed class TokenHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        public string? Form { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://identity.test/token", request.RequestUri?.AbsoluteUri);
            Assert.Equal("application/x-www-form-urlencoded", request.Content?.Headers.ContentType?.MediaType);
            Form = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(status) { Content = new StringContent(body) };
        }
    }
}
