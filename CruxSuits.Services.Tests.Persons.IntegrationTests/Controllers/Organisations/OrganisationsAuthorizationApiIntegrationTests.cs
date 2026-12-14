using System.Net;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Organisations;

public sealed class OrganisationsAuthorizationApiIntegrationTests
{
    private const string GetAllUrl = "/api/v1/Organisations";
    private const string GetByIdUrl = "/api/v1/Organisations/20000000-0000-0000-0000-000000000001";
    private const string CreateUrl = "/api/v1/Organisations";
    private const string UpdateUrl = "/api/v1/Organisations/20000000-0000-0000-0000-000000000001";
    private const string DeleteUrl = "/api/v1/Organisations/20000000-0000-0000-0000-000000000001";

    [Theory]
    [InlineData("GET", GetAllUrl)]
    [InlineData("GET", GetByIdUrl)]
    [InlineData("POST", CreateUrl)]
    [InlineData("PUT", UpdateUrl)]
    [InlineData("DELETE", DeleteUrl)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, string url)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture.Client, method, url, TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", GetAllUrl, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("GET", GetByIdUrl, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("POST", CreateUrl, TestAuthenticationMode.User, HttpStatusCode.Created)]
    [InlineData("PUT", UpdateUrl, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("DELETE", DeleteUrl, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("GET", GetAllUrl, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("GET", GetByIdUrl, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("POST", CreateUrl, TestAuthenticationMode.Service, HttpStatusCode.Created)]
    [InlineData("PUT", UpdateUrl, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    [InlineData("DELETE", DeleteUrl, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    public async Task AuthenticatedRequest_ToEndpoint_ReturnsExpectedStatus(
        string method,
        string url,
        TestAuthenticationMode mode,
        HttpStatusCode expectedStatus)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture.Client, method, url, mode);

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendRequestAsync(
        HttpClient client,
        string method,
        string url,
        TestAuthenticationMode mode) => method switch
    {
        "GET" => client.GetAsync(url, mode),
        "POST" => client.PostAsync(url, new OrganisationRequest
        {
            DisplayName = "Test organisation",
            AlternateName = "Test",
            OrganisationTypeId = 1
        }, mode),
        "PUT" => client.PutAsync(url, new UpdateOrganisationRequest
        {
            DisplayName = "Updated organisation",
            AlternateName = "Updated",
            OrganisationTypeId = 1
        }, mode),
        "DELETE" => client.DeleteAsync(url, mode),
        _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
    };
}
