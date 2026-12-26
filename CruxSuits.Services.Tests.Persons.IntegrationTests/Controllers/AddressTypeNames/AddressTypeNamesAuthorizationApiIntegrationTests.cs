using System.Net;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypeNames;

public sealed class AddressTypeNamesAuthorizationApiIntegrationTests
{
    private const string GetAllUrl = "/api/v1/AddressTypes/{id}/names";
    private const string GetByIdUrl = GetAllUrl + "/{language}";
    private const string CreateUrl = GetAllUrl;
    private const string UpdateUrl = GetByIdUrl;
    private const string DeleteUrl = GetByIdUrl;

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
        using var response = await SendRequestAsync(fixture, method, url, TestAuthenticationMode.Anonymous);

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
        string method, string url, TestAuthenticationMode mode, HttpStatusCode expectedStatus)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture, method, url, mode);

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendRequestAsync(PersonsIntegrationFixture fixture, string method,
        string url, TestAuthenticationMode mode)
    {
        url = url.Replace("{id}", fixture.SharedAddressTypeId.ToString(), StringComparison.Ordinal)
            .Replace("{language}", "en", StringComparison.Ordinal);
        return method switch
        {
            "GET" => fixture.Client.GetAsync(url, mode),
            "POST" => fixture.Client.PostAsync(url, new AddressTypeNameRequest { LanguageId = "fr", Name = "Adresse partagée" }, mode),
            "PUT" => fixture.Client.PutAsync(url, new UpdateAddressTypeNameRequest { Name = "Updated" }, mode),
            "DELETE" => fixture.Client.DeleteAsync(url, mode),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };
    }
}
