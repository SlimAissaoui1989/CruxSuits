using System.Net;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypes;

public sealed class BankAccountTypesAuthorizationApiIntegrationTests
{
    [Theory]
    [InlineData("GET", false)]
    [InlineData("GET", true)]
    [InlineData("POST", false)]
    [InlineData("PUT", true)]
    [InlineData("DELETE", true)]
    public async Task AnonymousRequest_ReturnsUnauthorized(string method, bool specific)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendAsync(fixture, method, specific, TestAuthenticationMode.Anonymous);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("GET", false, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("GET", true, TestAuthenticationMode.User, HttpStatusCode.OK)]
    [InlineData("POST", false, TestAuthenticationMode.User, HttpStatusCode.Created)]
    [InlineData("PUT", true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("DELETE", true, TestAuthenticationMode.User, HttpStatusCode.NoContent)]
    [InlineData("GET", false, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("GET", true, TestAuthenticationMode.Service, HttpStatusCode.OK)]
    [InlineData("POST", false, TestAuthenticationMode.Service, HttpStatusCode.Created)]
    [InlineData("PUT", true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    [InlineData("DELETE", true, TestAuthenticationMode.Service, HttpStatusCode.NoContent)]
    public async Task AuthenticatedRequest_ReturnsExpectedStatus(
        string method, bool specific, TestAuthenticationMode mode, HttpStatusCode expected)
    {
        await using var fixture = new PersonsIntegrationFixture();
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await SendAsync(fixture, method, specific, mode);
        Assert.Equal(expected, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendAsync(PersonsIntegrationFixture fixture, string method, bool specific, TestAuthenticationMode mode)
    {
        const string url = "/api/v1/BankAccountTypes";
        var target = specific ? $"{url}/{fixture.SharedBankAccountTypeId}" : url;
        var request = new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true };
        return method switch
        {
            "GET" => fixture.Client.GetAsync(target, mode),
            "POST" => fixture.Client.PostAsync(target, request, mode),
            "PUT" => fixture.Client.PutAsync(target, request, mode),
            "DELETE" => fixture.Client.DeleteAsync(target, mode),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };
    }
}
