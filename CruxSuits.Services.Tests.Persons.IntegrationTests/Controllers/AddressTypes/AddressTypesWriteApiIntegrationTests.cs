using System.Net;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypes;

public sealed class AddressTypesWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private const string AddressTypesUrl = "/api/v1/AddressTypes";

    [Fact]
    public async Task Create_ReturnsBadRequestWhenNeitherOwnerTypeIsAllowed()
    {
        using var response = await fixture.Client.PostAsync(AddressTypesUrl, new AddressTypeRequest(), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestWhenNeitherOwnerTypeIsAllowed()
    {
        using var response = await fixture.Client.PutAsync($"{AddressTypesUrl}/{fixture.NaturalPersonAddressTypeId}",
            new UpdateAddressTypeRequest(), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundForUnknownType()
    {
        using var response = await fixture.Client.PutAsync($"{AddressTypesUrl}/{int.MaxValue}",
            new UpdateAddressTypeRequest { IsNaturalPersonAddressType = true }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundForDeletedType()
    {
        using var response = await fixture.Client.PutAsync($"{AddressTypesUrl}/{fixture.DeletedAddressTypeId}",
            new UpdateAddressTypeRequest { IsOrganisationAddressType = true }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundForUnknownType()
    {
        using var response = await fixture.Client.DeleteAsync($"{AddressTypesUrl}/{int.MaxValue}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundForDeletedType()
    {
        using var response = await fixture.Client.DeleteAsync($"{AddressTypesUrl}/{fixture.DeletedAddressTypeId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
