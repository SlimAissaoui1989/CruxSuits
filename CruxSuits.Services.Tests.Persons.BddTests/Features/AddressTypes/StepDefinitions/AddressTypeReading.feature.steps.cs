using CruxSuits.Shared.DTOs.Persons.AddressType;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypes.StepDefinitions;

public sealed partial class AddressTypeSteps
{
    [Given("the standard address types exist")]
    public async Task GivenStandardAddressTypesExist()
    {
        await SeedAddressTypeAsync(false, true, "Registered Office", "Siège social", "المكتب المسجل");
        await SeedAddressTypeAsync(false, true, "Billing", "Facturation", "الفوترة");
        await SeedAddressTypeAsync(false, true, "Shipping", "Expédition", "الشحن");
        await SeedAddressTypeAsync(true, false, "Home", "Domicile", "المنزل");
        await SeedAddressTypeAsync(true, false, "Work", "Travail", "العمل");
        await SeedAddressTypeAsync(true, false, "Mailing", "Adresse postale", "العنوان البريدي");
    }

    [Given(@"^an address type named ""([^""]+)"" is available for natural persons and organisations$")]
    public async Task GivenSharedAddressTypeExists(string name) =>
        _addressTypeId = await SeedAddressTypeAsync(true, true, name);

    [When(@"^the client lists address types in language ""([^""]+)""$")]
    public Task WhenClientListsAddressTypes(string languageId) =>
        GetInLanguageAsync(AddressTypesUrl, languageId);

    [When(@"^the client lists address types for (natural persons|organisations) in language ""([^""]+)""$")]
    public Task WhenClientListsAddressTypesForOwner(string ownerType, string languageId)
    {
        var personBaseType = ownerType == "natural persons" ? "Persons" : "Organisations";
        return GetInLanguageAsync($"{AddressTypesUrl}?personBaseType={personBaseType}", languageId);
    }

    [When(@"^the client requests address type (\d+) in language ""([^""]+)""$")]
    public Task WhenClientRequestsAddressType(int id, string languageId) =>
        GetInLanguageAsync(AddressTypeUrl(id), languageId);

    [When(@"^the client requests the deleted address type in language ""([^""]+)""$")]
    public Task WhenClientRequestsDeletedAddressType(string languageId) =>
        GetInLanguageAsync(AddressTypeUrl(_addressTypeId), languageId);

    [Then(@"^the address type list contains type (\d+) named ""([^""]+)""$")]
    public async Task ThenListContainsType(int id, string name)
    {
        var types = await ReadResponseAsync<AddressTypeResponse[]>();
        var type = Assert.Single(types, value => value.Id == id);
        Assert.Equal(name, type.Name);
    }

    [Then("the address type list contains only types available for natural persons")]
    public async Task ThenListContainsOnlyNaturalPersonTypes()
    {
        var types = await ReadResponseAsync<AddressTypeResponse[]>();
        Assert.NotEmpty(types);
        Assert.All(types, type => Assert.True(type.IsNaturalPersonAddressType));
    }

    [Then("the address type list contains only types available for organisations")]
    public async Task ThenListContainsOnlyOrganisationTypes()
    {
        var types = await ReadResponseAsync<AddressTypeResponse[]>();
        Assert.NotEmpty(types);
        Assert.All(types, type => Assert.True(type.IsOrganisationAddressType));
    }

    [Then("the address type list contains the shared address type")]
    public async Task ThenListContainsSharedType()
    {
        var types = await ReadResponseAsync<AddressTypeResponse[]>();
        var type = Assert.Single(types, value => value.Id == _addressTypeId);
        Assert.True(type.IsNaturalPersonAddressType);
        Assert.True(type.IsOrganisationAddressType);
    }

    [Then("the address type response is an empty JSON array")]
    public async Task ThenResponseIsEmptyArray() =>
        Assert.Empty(await ReadResponseAsync<AddressTypeResponse[]>());

    [Then("the deleted address type is absent from the response")]
    public async Task ThenDeletedTypeIsAbsent() =>
        Assert.DoesNotContain(await ReadResponseAsync<AddressTypeResponse[]>(), type => type.Id == _addressTypeId);

    [Then(@"^the address type response identifies type (\d+) as ""([^""]+)""$")]
    public async Task ThenResponseIdentifiesType(int id, string name)
    {
        var type = await ReadResponseAsync<AddressTypeResponse>();
        Assert.Equal(id, type.Id);
        Assert.Equal(name, type.Name);
    }

    private async Task GetInLanguageAsync(string url, string languageId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.TryAddWithoutValidation("Accept-Language", languageId);
        _response = await Client.SendAsync(request, TestAuthenticationMode.User);
    }
}
