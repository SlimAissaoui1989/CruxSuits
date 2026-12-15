using System.Net;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Currencies;

public sealed class CurrenciesAuthorizationApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string GetAllUrl = "/api/v1/Currencies";
    private const string GetByIdUrl = "/api/v1/Currencies/USD";
    private const string CreateUrl = "/api/v1/Currencies";
    private const string UpdateUrl = "/api/v1/Currencies/USD";
    private const string DeleteUrl = "/api/v1/Currencies/USD";

    [Theory]
    [InlineData("GET", GetAllUrl)]
    [InlineData("GET", GetByIdUrl)]
    [InlineData("POST", CreateUrl)]
    [InlineData("PUT", UpdateUrl)]
    [InlineData("DELETE", DeleteUrl)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, string url)
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, method, url, TestAuthenticationMode.Anonymous);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(GetAllUrl)]
    [InlineData(GetByIdUrl)]
    public async Task UserRequest_ToReadEndpoint_ReturnsOk(string url)
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", url, TestAuthenticationMode.User, acceptLanguage: "en");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", CreateUrl, HttpStatusCode.Conflict)]
    [InlineData("PUT", UpdateUrl, HttpStatusCode.NoContent)]
    [InlineData("DELETE", DeleteUrl, HttpStatusCode.NoContent)]
    public async Task UserRequest_ToWriteEndpoint_IsAuthorized(string method, string url, HttpStatusCode expectedStatus)
    {
        await using var isolatedFixture = new ReferenceDataServiceIntegrationFixture();
        await isolatedFixture.InitializeAsync(TestContext.Current.CancellationToken);
        object? body = method switch
        {
            "POST" => new { Id = "USD", NumericCode = "840", Symbol = "$", DecimalSeparator = '.', MinorUnit = (byte)2 },
            "PUT" => new { NumericCode = "840", Symbol = "$", DecimalSeparator = '.', MinorUnit = (byte)2 },
            _ => null
        };

        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(isolatedFixture.Client, method, url, TestAuthenticationMode.User, body);
        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
