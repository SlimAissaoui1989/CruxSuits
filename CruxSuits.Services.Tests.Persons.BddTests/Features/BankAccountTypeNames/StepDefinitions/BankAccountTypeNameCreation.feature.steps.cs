using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypeNames.StepDefinitions;

public sealed partial class BankAccountTypeNameSteps
{
    private string _storedName = "";

    [Given("a bank account type exists")]
    public async Task GivenTypeExists() => _typeId = await CreateTypeAsync();

    [Given(@"^no translation exists for the bank account type in language ""([^""]+)""$")]
    public void GivenNoTranslation(string language) => _language = language;

    [Given("a bank account type has a translation in language {string}")]
    public async Task GivenTranslation(string language)
    {
        _typeId = await CreateTypeAsync();
        _language = language;
        await SeedNameAsync(language, "Current account");
    }

    [Given("no bank account type exists with the requested ID")]
    public void GivenUnknownType() => _typeId = int.MaxValue;

    [When(@"^the client creates a bank account type name ""([^""]+)"" in language ""([^""]+)""$")]
    public Task WhenCreatesName(string name, string language) => CreateNameAsync(language, name);

    [When(@"^the client creates another translation for the bank account type in language ""([^""]+)""$")]
    public Task WhenCreatesDuplicate(string language) => CreateNameAsync(language, "Another name");

    [When("the client creates a translation for the requested bank account type")]
    public Task WhenCreatesForUnknownType() => CreateNameAsync("en", "Current account");

    [When(@"^the client creates a bank account type name in language ""([^""]+)""$")]
    public Task WhenCreatesForLanguage(string language) => CreateNameAsync(language, "Current account");

    [When(@"^the client creates a bank account type name with a (blank|whitespace-only) ""name""$")]
    public Task WhenCreatesInvalidName(string condition) => CreateNameAsync("en", condition == "blank" ? "" : "   ");

    [Then(@"^the bank account type name is stored for the bank account type and language ""([^""]+)""$")]
    public async Task ThenNameStored(string language)
    {
        var name = await FindNameAsync(language);
        Assert.NotNull(name);
        Assert.Equal(_typeId, name.BankAccountTypeId);
        Assert.Equal(language, name.LanguageId);
        _storedName = name.Name;
    }

    [Then(@"^the stored name is ""([^""]+)""$")]
    public void ThenStoredName(string name) => Assert.Equal(name, _storedName);

    private async Task CreateNameAsync(string language, string name) =>
        _response = await Client.PostAsync(NamesUrl(_typeId), new { LanguageId = language, Name = name }, TestAuthenticationMode.User);
}
