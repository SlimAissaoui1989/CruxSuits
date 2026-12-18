using CruxSuits.Shared.DTOs.Persons.Address;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Addresses;

internal static class AddressTestData
{
    internal static string CollectionUrl(bool organisation, Guid? ownerId = null)
    {
        var ownerType = organisation ? "Organisations" : "Persons";
        var id = ownerId ?? (organisation ? PersonsIntegrationFixture.SeededOrganisationId : PersonsIntegrationFixture.SeededNaturalPersonId);
        return $"/api/v1/{ownerType}/{id}/Addresses";
    }

    internal static string ItemUrl(PersonsIntegrationFixture fixture, bool organisation) =>
        $"{CollectionUrl(organisation)}/{AddressId(fixture, organisation)}";

    internal static int AddressId(PersonsIntegrationFixture fixture, bool organisation) =>
        organisation ? fixture.OrganisationAddressId : fixture.NaturalPersonAddressId;

    internal static int AddressTypeId(PersonsIntegrationFixture fixture, bool organisation) =>
        organisation ? fixture.OrganisationAddressTypeId : fixture.NaturalPersonAddressTypeId;

    internal static AddressRequest CreateRequest(PersonsIntegrationFixture fixture, bool organisation) => new()
    {
        AddressString = "36 Market Street",
        PostalCode = "1000",
        LocalityId = "TN-TU-BRD",
        AddressTypeId = AddressTypeId(fixture, organisation),
        Note = "Integration test"
    };

    internal static UpdateAddressRequest UpdateRequest(PersonsIntegrationFixture fixture, bool organisation) => new()
    {
        AddressString = "48 Market Street",
        PostalCode = "2000",
        LocalityId = "TN-TU-BRD",
        AddressTypeId = AddressTypeId(fixture, organisation),
        Note = "Updated address"
    };
}
