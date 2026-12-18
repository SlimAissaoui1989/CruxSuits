using System.Net;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Addresses;

public sealed class AddressesWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsBadRequestForInvalidAddressData(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation);
        var request = AddressTestData.CreateRequest(fixture, organisation);
        var invalidRequests = new[]
        {
            request with { AddressString = "" },
            request with { PostalCode = "" },
            request with { LocalityId = "" },
            request with { AddressTypeId = 0 },
            request with { AddressTypeId = int.MaxValue },
            request with { AddressTypeId = AddressTestData.AddressTypeId(fixture, !organisation) },
            request with { LocalityId = "ZZ-ZZ-ZZZ" }
        };

        foreach (var invalidRequest in invalidRequests)
        {
            using var response = await fixture.Client.PostAsync(url, invalidRequest, TestAuthenticationMode.User);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsBadRequestForInvalidAddressData(bool organisation)
    {
        var url = AddressTestData.ItemUrl(fixture, organisation);
        var request = AddressTestData.UpdateRequest(fixture, organisation);
        var invalidRequests = new[]
        {
            request with { AddressString = "" },
            request with { PostalCode = "" },
            request with { LocalityId = "" },
            request with { AddressTypeId = 0 },
            request with { AddressTypeId = int.MaxValue },
            request with { AddressTypeId = AddressTestData.AddressTypeId(fixture, !organisation) },
            request with { LocalityId = "ZZ-ZZ-ZZZ" }
        };

        foreach (var invalidRequest in invalidRequests)
        {
            using var response = await fixture.Client.PutAsync(url, invalidRequest, TestAuthenticationMode.User);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsNotFoundWhenOwnerDoesNotExist(bool organisation)
    {
        using var response = await fixture.Client.PostAsync(AddressTestData.CollectionUrl(organisation, Guid.NewGuid()),
            AddressTestData.CreateRequest(fixture, organisation), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsNotFoundForUnknownAddressOrAnotherOwnersAddress(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation);
        var request = AddressTestData.UpdateRequest(fixture, organisation);
        using var unknown = await fixture.Client.PutAsync($"{url}/{int.MaxValue}", request, TestAuthenticationMode.User);
        using var other = await fixture.Client.PutAsync($"{url}/{AddressTestData.AddressId(fixture, !organisation)}", request, TestAuthenticationMode.User);
        using var unknownOwner = await fixture.Client.PutAsync($"{AddressTestData.CollectionUrl(organisation, Guid.NewGuid())}/{AddressTestData.AddressId(fixture, organisation)}", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOwner.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Remove_ReturnsNotFoundForUnknownAddressOrAnotherOwnersAddress(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation);
        using var unknown = await fixture.Client.DeleteAsync($"{url}/{int.MaxValue}", TestAuthenticationMode.User);
        using var other = await fixture.Client.DeleteAsync($"{url}/{AddressTestData.AddressId(fixture, !organisation)}", TestAuthenticationMode.User);
        using var unknownOwner = await fixture.Client.DeleteAsync($"{AddressTestData.CollectionUrl(organisation, Guid.NewGuid())}/{AddressTestData.AddressId(fixture, organisation)}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOwner.StatusCode);
    }
}
