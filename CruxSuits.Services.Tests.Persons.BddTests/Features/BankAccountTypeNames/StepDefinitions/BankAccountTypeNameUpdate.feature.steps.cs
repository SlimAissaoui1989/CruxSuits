using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypeNames.StepDefinitions;

public sealed partial class BankAccountTypeNameSteps
{
    private string _updatedName = "";

    [Given("a bank account type has the following translation:")]
    public async Task GivenTranslationTable(Table table)
    {
        _typeId = await CreateTypeAsync();
        var row = table.Rows[0];
        _language = row["Language"];
        await SeedNameAsync(_language, row["Name"]);
    }

    [When("the client updates the translation with:")]
    public async Task WhenUpdates(Table table)
    {
        _updatedName = table.Rows[0]["Name"];
        _response = await Client.PutAsync(NameUrl(_typeId, _language), new { Name = _updatedName }, TestAuthenticationMode.User);
    }

    [When(@"^the client updates the translation for the bank account type and language ""([^""]+)""$")]
    public async Task WhenUpdatesMissing(string language) =>
        _response = await Client.PutAsync(NameUrl(_typeId, language), new { Name = "Updated name" }, TestAuthenticationMode.User);

    [Then("the updated bank account type name can be retrieved")]
    public async Task ThenUpdatedName()
    {
        _response?.Dispose();
        _response = await Client.GetAsync(NameUrl(_typeId, _language), TestAuthenticationMode.User);
        Assert.True(_response.IsSuccessStatusCode);
        Assert.Equal(_updatedName, (await ReadResponseAsync<NameResponse>()).Name);
    }

    [Then("the bank account type and language remain unchanged")]
    public async Task ThenUnchangedKeys()
    {
        var response = await ReadResponseAsync<NameResponse>();
        Assert.Equal(_typeId, response.BankAccountTypeId);
        Assert.Equal(_language, response.LanguageId);
        var stored = await FindNameAsync(_language);
        Assert.NotNull(stored);
        Assert.Equal(_updatedName, stored.Name);
    }
}
