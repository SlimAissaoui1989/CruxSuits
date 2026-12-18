using System.Net;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Addresses;

public sealed class AddressesAuthorizationApiIntegrationTests
{
    [Theory]
    [InlineData("GET", false, false)]
    [InlineData("GET", false, true)]
    [InlineData("POST", false, false)]
    [InlineData("PUT", false, true)]
    [InlineData("DELETE", false, true)]
    [InlineData("GET", true, false)]
    [InlineData("GET", true, true)]
    [InlineData("POST", true, false)]
    [InlineData("PUT", true, true)]
    [InlineData("DELETE", true, true)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, bool organisation, bool singleAddress)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture, method, organisation, singleAddress, TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", false, false, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("GET", false, true, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("POST", false, false, TestAuthenticationMode.User, HttpStatusCode.Created)]
    [InlineData("PUT", false, true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("DELETE", false, true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("GET", true, false, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("GET", true, true, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("POST", true, false, TestAuthenticationMode.User, HttpStatusCode.Created)]
    [InlineData("PUT", true, true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("DELETE", true, true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("GET", false, false, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("GET", false, true, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("POST", false, false, TestAuthenticationMode.Service, HttpStatusCode.Created)]
    [InlineData("PUT", false, true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    [InlineData("DELETE", false, true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    [InlineData("GET", true, false, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("GET", true, true, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("POST", true, false, TestAuthenticationMode.Service, HttpStatusCode.Created)]
    [InlineData("PUT", true, true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    [InlineData("DELETE", true, true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    public async Task AuthenticatedRequest_ToEndpoint_ReturnsExpectedStatus(
        string method, bool organisation, bool singleAddress, TestAuthenticationMode mode, HttpStatusCode expectedStatus)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendRequestAsync(fixture, method, organisation, singleAddress, mode);

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendRequestAsync(PersonsIntegrationFixture fixture, string method,
        bool organisation, bool singleAddress, TestAuthenticationMode mode)
    {
        var url = singleAddress ? AddressTestData.ItemUrl(fixture, organisation) : AddressTestData.CollectionUrl(organisation);

        return method switch
        {
            "GET" => fixture.Client.GetAsync(url, mode),
            "POST" => fixture.Client.PostAsync(url, AddressTestData.CreateRequest(fixture, organisation), mode),
            "PUT" => fixture.Client.PutAsync(url, AddressTestData.UpdateRequest(fixture, organisation), mode),
            "DELETE" => fixture.Client.DeleteAsync(url, mode),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };
    }
}
