using System.Net;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Countries;

public sealed class CountriesAuthorizationApiIntegrationTests
{
    private const string GetAllUrl = "/api/v1/Countries";
    private const string PhoneCodeOptionsUrl = "/api/v1/Countries/phone-code-options";
    private const string GetByIdUrl = "/api/v1/Countries/US";
    private const string ExistsUrl = "/api/v1/Countries/US/exists";
    private const string CreateUrl = "/api/v1/Countries";
    private const string UpdateUrl = "/api/v1/Countries/US";
    private const string DeleteUrl = "/api/v1/Countries/US";

    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CountriesAuthorizationApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [Theory]
    [InlineData("GET", GetAllUrl)]
    [InlineData("GET", GetByIdUrl)]
    [InlineData("GET", ExistsUrl)]
    [InlineData("POST", CreateUrl)]
    [InlineData("PUT", UpdateUrl)]
    [InlineData("DELETE", DeleteUrl)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, string url)
    {
        using var response = await SendRequestAsync(_fixture.Client, method, url, TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", PhoneCodeOptionsUrl, TestAuthenticationMode.Anonymous)]
    [InlineData("GET", GetAllUrl, TestAuthenticationMode.User)]
    [InlineData("GET", GetByIdUrl, TestAuthenticationMode.User)]
    [InlineData("GET", ExistsUrl, TestAuthenticationMode.Service)]
    public async Task AuthorizedRequest_ToReadEndpoint_ReturnsExpectedStatus(
        string method,
        string url,
        TestAuthenticationMode mode)
    {
        using var response = await SendRequestAsync(_fixture.Client, method, url, mode);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", CreateUrl, TestAuthenticationMode.User, HttpStatusCode.Created)]
    [InlineData("PUT", UpdateUrl, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("DELETE", DeleteUrl, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    public async Task AuthorizedRequest_ToWriteEndpoint_ReturnsExpectedStatus(
        string method,
        string url,
        TestAuthenticationMode mode,
        HttpStatusCode expectedStatus)
    {
        await using var fixture = new ReferenceDataServiceIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture.Client, method, url, mode);

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", ExistsUrl, TestAuthenticationMode.User)]
    public async Task UserRequest_ToServiceOnlyEndpoint_ReturnsForbidden(string method, string url, TestAuthenticationMode mode)
    {
        using var response = await SendRequestAsync(_fixture.Client, method, url, mode);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendRequestAsync(
        HttpClient client,
        string method,
        string url,
        TestAuthenticationMode mode)
    {
        if (method == "GET")
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Accept-Language", "en");
            return await client.SendAsync(request, mode);
        }

        return method switch
        {
            "POST" => await client.PostAsync(url, new
            {
                Id = "QX",
                Alpha3Code = "QXZ",
                NumericCode = "997",
                PhoneCode = "+999",
                CurrencyId = "USD"
            }, mode),
            "PUT" => await client.PutAsync(url, new
            {
                Alpha3Code = "USA",
                NumericCode = "840",
                PhoneCode = "+1",
                CurrencyId = "USD"
            }, mode),
            "DELETE" => await client.DeleteAsync(url, mode),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };
    }
}
