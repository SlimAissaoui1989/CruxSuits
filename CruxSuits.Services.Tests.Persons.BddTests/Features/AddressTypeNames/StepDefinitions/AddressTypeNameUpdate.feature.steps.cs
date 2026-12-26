using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypeNames.StepDefinitions;

public sealed partial class AddressTypeNameSteps
{
    private int _updatedTypeId;
    private string _updatedLanguage = "";
    private string _updatedName = "";

    [Given(@"^address type (\d+) has the following translation:$")]
    public async Task GivenAddressTypeHasTranslation(int id, Table table)
    {
        var row = table.Rows[0];
        _updatedTypeId = id;
        _updatedLanguage = row["Language"];
        await SeedNameAsync(id, _updatedLanguage, row["Name"]);
    }

    [When("the client updates the translation with:")]
    public async Task WhenClientUpdatesTranslation(Table table)
    {
        _updatedName = table.Rows[0]["Name"];
        _response = await Client.PutAsync(NameUrl(_updatedTypeId, _updatedLanguage),
            new { Name = _updatedName }, TestAuthenticationMode.User);
    }

    [When(@"^the client updates the translation for address type (\d+) and language ""([^""]+)""$")]
    public async Task WhenClientUpdatesMissingTranslation(int id, string language) =>
        _response = await Client.PutAsync(NameUrl(id, language), new { Name = "Updated name" }, TestAuthenticationMode.User);

    [Then("the updated address type name can be retrieved")]
    public async Task ThenUpdatedNameCanBeRetrieved()
    {
        _response?.Dispose();
        _response = await Client.GetAsync(NameUrl(_updatedTypeId, _updatedLanguage), TestAuthenticationMode.User);
        var name = await ReadResponseAsync<NameResponse>();
        Assert.Equal(_updatedName, name.Name);
    }

    [Then("the address type and language remain unchanged")]
    public async Task ThenTypeAndLanguageRemainUnchanged()
    {
        var name = await ReadResponseAsync<NameResponse>();
        Assert.Equal(_updatedLanguage, name.LanguageId);
        var storedName = await FindNameAsync(_updatedTypeId, _updatedLanguage);
        Assert.NotNull(storedName);
        Assert.Equal(_updatedTypeId, storedName.AddressTypeId);
        Assert.Equal(_updatedName, storedName.Name);
    }
}
