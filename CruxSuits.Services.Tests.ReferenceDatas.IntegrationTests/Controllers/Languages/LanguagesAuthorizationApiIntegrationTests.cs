using System.Net;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Languages;

public sealed class LanguagesAuthorizationApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string GetAllUrl = "/api/v1/Languages";
    private const string GetByIdUrl = "/api/v1/Languages/en";
    private const string CreateUrl = "/api/v1/Languages";
    private const string UpdateUrl = "/api/v1/Languages/en";
    private const string DeleteUrl = "/api/v1/Languages/en";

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
        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(fixture.Client, "GET", url, TestAuthenticationMode.User);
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
            "POST" => new { Id = "en", EnglishName = "English", NativeName = "English", IsRightToLeft = false },
            "PUT" => new { EnglishName = "English", NativeName = "English", IsRightToLeft = false },
            _ => null
        };

        using var response = await ReferenceDatasAuthorizationRequestHelper.SendAsync(isolatedFixture.Client, method, url, TestAuthenticationMode.User, body);
        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
