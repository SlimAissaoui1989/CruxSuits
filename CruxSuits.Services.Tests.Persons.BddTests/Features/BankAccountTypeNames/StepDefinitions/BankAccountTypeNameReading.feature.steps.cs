using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypeNames.StepDefinitions;

public sealed partial class BankAccountTypeNameSteps
{
    private readonly Dictionary<string, string> _expectedTranslations = [];

    [Given("a bank account type has the following translations:")]
    public async Task GivenTranslations(Table table)
    {
        _typeId = await CreateTypeAsync();
        foreach (var row in table.Rows)
        {
            var language = row["Language"];
            var name = row["Name"];
            await SeedNameAsync(language, name);
            _expectedTranslations.Add(language, name);
        }
    }

    [Given("a bank account type exists without translations")]
    public async Task GivenTypeWithoutTranslations() => _typeId = await CreateTypeAsync();

    [Given(@"^a bank account type has a translation ""([^""]+)"" in language ""([^""]+)""$")]
    public async Task GivenNamedTranslation(string name, string language)
    {
        _typeId = await CreateTypeAsync();
        await SeedNameAsync(language, name);
    }

    [Given(@"^a bank account type has no translation in language ""([^""]+)""$")]
    public async Task GivenNoTranslationForLanguage(string language)
    {
        _typeId = await CreateTypeAsync();
        _language = language;
    }

    [When("the client requests all names for the bank account type")]
    public async Task WhenRequestsAll() =>
        _response = await Client.GetAsync(NamesUrl(_typeId), TestAuthenticationMode.User);

    [When("the client requests all names for the requested bank account type")]
    public async Task WhenRequestsUnknown() =>
        _response = await Client.GetAsync(NamesUrl(_typeId), TestAuthenticationMode.User);

    [When(@"^the client requests the name for the bank account type and language ""([^""]+)""$")]
    public async Task WhenRequestsName(string language) =>
        _response = await Client.GetAsync(NameUrl(_typeId, language), TestAuthenticationMode.User);

    [Then(@"^the response contains (\d+) bank account type names$")]
    public async Task ThenContainsNames(int count) => Assert.Equal(count, (await ReadResponseAsync<NameResponse[]>()).Length);

    [Then("each bank account type name contains its language and name")]
    public async Task ThenTranslationsMatch()
    {
        var names = await ReadResponseAsync<NameResponse[]>();
        Assert.Equal(_expectedTranslations.Count, names.Length);
        foreach (var expected in _expectedTranslations)
        {
            var name = Assert.Single(names, value => value.LanguageId == expected.Key);
            Assert.Equal(_typeId, name.BankAccountTypeId);
            Assert.Equal(expected.Value, name.Name);
        }
    }

    [Then(@"^the response contains the expected name ""([^""]+)""$")]
    public async Task ThenExpectedName(string name) => Assert.Equal(name, (await ReadResponseAsync<NameResponse>()).Name);

    [Then(@"^the bank account type name response contains the bank account type and language ""([^""]+)""$")]
    public async Task ThenTypeAndLanguage(string language)
    {
        var name = await ReadResponseAsync<NameResponse>();
        Assert.Equal(_typeId, name.BankAccountTypeId);
        Assert.Equal(language, name.LanguageId);
    }
}
