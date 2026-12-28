using CruxSuits.Shared.DTOs.Persons.BankAccount;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccounts;

internal static class BankAccountTestData
{
    internal static Guid OwnerId(bool organisation) =>
        organisation ? PersonsIntegrationFixture.SeededOrganisationId : PersonsIntegrationFixture.SeededNaturalPersonId;

    internal static Guid EmptyOwnerId(bool organisation) =>
        organisation ? PersonsIntegrationFixture.EmptyOrganisationId : PersonsIntegrationFixture.EmptyNaturalPersonId;

    internal static string CollectionUrl(bool organisation, Guid? ownerId = null)
    {
        var ownerType = organisation ? "Organisations" : "Persons";
        return $"/api/v1/{ownerType}/{ownerId ?? OwnerId(organisation)}/BankAccounts";
    }

    internal static int AccountId(PersonsIntegrationFixture fixture, bool organisation) =>
        organisation ? fixture.OrganisationBankAccountId : fixture.NaturalPersonBankAccountId;

    internal static int SecondAccountId(PersonsIntegrationFixture fixture, bool organisation) =>
        organisation ? fixture.SecondOrganisationBankAccountId : fixture.SecondNaturalPersonBankAccountId;

    internal static int TypeId(PersonsIntegrationFixture fixture, bool organisation) =>
        organisation ? fixture.OrganisationBankAccountTypeId : fixture.NaturalPersonBankAccountTypeId;

    internal static string ItemUrl(PersonsIntegrationFixture fixture, bool organisation) =>
        $"{CollectionUrl(organisation)}/{AccountId(fixture, organisation)}";

    internal static BankAccountRequest CreateRequest(PersonsIntegrationFixture fixture, bool organisation) => new()
    {
        Iban = $"T{Guid.NewGuid():N}"[..20],
        BankName = "Integration Bank",
        CountryId = 1,
        BankAccountTypeId = TypeId(fixture, organisation)
    };

    internal static BankAccountRequest UpdateRequest(PersonsIntegrationFixture fixture) =>
        new()
        {
            Iban = $"U{Guid.NewGuid():N}"[..20],
            BankName = "Updated Bank",
            CountryId = 2,
            BankAccountTypeId = fixture.SharedBankAccountTypeId
        };
}
