using System.Net;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.AdministrativeAreas;

public sealed class AdministrativeAreasAuthorizationApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string GetAllUrl = "/api/v1/Countries/TN/AdministrativeAreas";
    private const string GetByCodeUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU";
    private const string ExistsUrl = "/api/v1/AdministrativeAreas/TN-TU/exists";
    private const string CreateUrl = "/api/v1/Countries/TN/AdministrativeAreas";
    private const string DeleteUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU";

    [Theory]
    [InlineData("GET", GetAllUrl)]
    [InlineData("GET", GetByCodeUrl)]
    [InlineData("GET", ExistsUrl)]
    [InlineData("POST", CreateUrl)]
    [InlineData("DELETE", DeleteUrl)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, string url)
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, method, url, TestAuthenticationMode.Anonymous);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(GetAllUrl, TestAuthenticationMode.User)]
    [InlineData(GetByCodeUrl, TestAuthenticationMode.User)]
    [InlineData(ExistsUrl, TestAuthenticationMode.Service)]
    public async Task AuthorizedRequest_ToReadEndpoint_ReturnsOk(string url, TestAuthenticationMode mode)
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", url, mode, acceptLanguage: "en");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserRequest_ToExistsEndpoint_ReturnsForbidden()
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", ExistsUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", CreateUrl, HttpStatusCode.Conflict)]
    [InlineData("DELETE", DeleteUrl, HttpStatusCode.NoContent)]
    public async Task UserRequest_ToWriteEndpoint_IsAuthorized(string method, string url, HttpStatusCode expectedStatus)
    {
        await using var isolatedFixture = new ReferenceDataServiceIntegrationFixture();
        await isolatedFixture.InitializeAsync(TestContext.Current.CancellationToken);
        var body = method == "POST" ? new { Code = "TU" } : null;

        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(isolatedFixture.Client, method, url, TestAuthenticationMode.User, body);
        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
