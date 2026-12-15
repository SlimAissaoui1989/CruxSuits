using System.Net;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.LocalityNames;

public sealed class LocalityNamesAuthorizationApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string GetAllUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities/BRD/names";
    private const string GetByLanguageUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities/BRD/names/en";
    private const string GetNameValueUrl = "/api/v1/Localities/TN-TU-BRD/names/fr/value";
    private const string CreateUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities/BRD/names";
    private const string UpdateUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities/BRD/names/en";
    private const string DeleteUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities/BRD/names/en";

    [Theory]
    [InlineData("GET", GetAllUrl)]
    [InlineData("GET", GetByLanguageUrl)]
    [InlineData("GET", GetNameValueUrl)]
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
    [InlineData(GetByLanguageUrl)]
    public async Task UserRequest_ToReadEndpoint_ReturnsOk(string url)
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", url, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UserRequest_ToNameValueEndpoint_ReturnsForbidden()
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", GetNameValueUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task ServiceRequest_ToNameValueEndpoint_ReturnsOk()
    {
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", GetNameValueUrl, TestAuthenticationMode.Service);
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
            "POST" => new { LanguageId = "en", Name = "Le Bardo" },
            "PUT" => new { Name = "Le Bardo" },
            _ => null
        };

        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(isolatedFixture.Client, method, url, TestAuthenticationMode.User, body);
        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
