using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Addresses;

public sealed class AddressesReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsOnlyAddressesOwnedByRequestedOwner(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(AddressTestData.CollectionUrl(organisation), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var addresses = await response.Content.ReadFromJsonAsync<AddressResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(addresses);
        var address = Assert.Single(addresses);
        Assert.Equal(AddressTestData.AddressId(fixture, organisation), address.Id);
        Assert.Equal(AddressTestData.AddressTypeId(fixture, organisation), address.AddressTypeId);
        Assert.Equal("Le Bardo", address.LocalityName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsEmptyArrayWhenOwnerHasNoAddresses(bool organisation)
    {
        var id = organisation ? PersonsIntegrationFixture.EmptyOrganisationId : PersonsIntegrationFixture.EmptyNaturalPersonId;
        using var response = await fixture.Client.GetAsync(AddressTestData.CollectionUrl(organisation, id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var addresses = await response.Content.ReadFromJsonAsync<AddressResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(addresses);
        Assert.Empty(addresses);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsNotFoundWhenOwnerDoesNotExist(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(AddressTestData.CollectionUrl(organisation, Guid.NewGuid()), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsNotFoundForUnsupportedOwnerType()
    {
        using var response = await fixture.Client.GetAsync($"/api/v1/Companies/{PersonsIntegrationFixture.SeededOrganisationId}/Addresses", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false, "en", "Le Bardo")]
    [InlineData(true, "fr", "Le Bardo")]
    [InlineData(false, "ar", "باردو")]
    [InlineData(true, "ar", "باردو")]
    public async Task GetById_ReturnsOwnedAddressWithLocalityNameInRequestedLanguage(bool organisation, string languageId, string localityName)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, AddressTestData.ItemUrl(fixture, organisation));
        request.Headers.TryAddWithoutValidation("Accept-Language", languageId);
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var address = await response.Content.ReadFromJsonAsync<AddressResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(address);
        Assert.Equal(AddressTestData.AddressId(fixture, organisation), address.Id);
        Assert.Equal("TN-TU-BRD", address.LocalityId);
        Assert.Equal(localityName, address.LocalityName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundForUnknownAddressOrAnotherOwnersAddress(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation);
        using var unknown = await fixture.Client.GetAsync($"{url}/{int.MaxValue}", TestAuthenticationMode.User);
        using var other = await fixture.Client.GetAsync($"{url}/{AddressTestData.AddressId(fixture, !organisation)}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundWhenOwnerDoesNotExist(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation, Guid.NewGuid());
        using var response = await fixture.Client.GetAsync($"{url}/{AddressTestData.AddressId(fixture, organisation)}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
