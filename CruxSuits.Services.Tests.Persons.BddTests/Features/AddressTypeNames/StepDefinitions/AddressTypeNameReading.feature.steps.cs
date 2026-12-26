using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypeNames.StepDefinitions;

public sealed partial class AddressTypeNameSteps
{
    private readonly Dictionary<string, string> _expectedTranslations = [];

    [Given(@"^address type (\d+) has the following translations:$")]
    public async Task GivenAddressTypeHasTranslations(int id, Table table)
    {
        await PrepareTypeAsync(id);
        foreach (var row in table.Rows)
        {
            var language = row["Language"];
            var name = row["Name"];
            await SeedNameAsync(id, language, name);
            _expectedTranslations.Add(language, name);
        }
    }

    [Given(@"^address type (\d+) exists without translations$")]
    public Task GivenAddressTypeWithoutTranslations(int id) => PrepareTypeAsync(id);

    [Given(@"^address type (\d+) has a translation in language ""([^""]+)""$")]
    public Task GivenAddressTypeHasTranslation(int id, string language)
    {
        var name = language switch
        {
            "en" => "Registered Office",
            "fr" => "Siège social",
            "ar" => "المكتب المسجل",
            _ => throw new ArgumentOutOfRangeException(nameof(language))
        };
        return SeedNameAsync(id, language, name);
    }

    [Given(@"^address type (\d+) has no translation in language ""([^""]+)""$")]
    public Task GivenAddressTypeHasNoTranslation(int id, string language) => PrepareTypeAsync(id);

    [When(@"^the client requests all names for address type (\d+)$")]
    public async Task WhenClientRequestsAllNames(int id) =>
        _response = await Client.GetAsync(NamesUrl(id), TestAuthenticationMode.User);

    [When(@"^the client requests the name for address type (\d+) and language ""([^""]+)""$")]
    public async Task WhenClientRequestsName(int id, string language) =>
        _response = await Client.GetAsync(NameUrl(id, language), TestAuthenticationMode.User);

    [Then(@"^the response contains (\d+) address type names$")]
    public async Task ThenResponseContainsNames(int count)
    {
        var names = await ReadResponseAsync<NameResponse[]>();
        Assert.Equal(count, names.Length);
    }

    [Then("each address type name contains its language and name")]
    public async Task ThenEachNameContainsLanguageAndName()
    {
        var names = await ReadResponseAsync<NameResponse[]>();
        Assert.Equal(_expectedTranslations.Count, names.Length);
        foreach (var expected in _expectedTranslations)
        {
            var name = Assert.Single(names, value => value.LanguageId == expected.Key);
            Assert.Equal(expected.Value, name.Name);
        }
    }

    [Then(@"^the response contains the expected name ""([^""]+)""$")]
    public async Task ThenResponseContainsExpectedName(string name) =>
        Assert.Equal(name, (await ReadResponseAsync<NameResponse>()).Name);

    [Then(@"^the address type name response contains address type (\d+) and language ""([^""]+)""$")]
    public async Task ThenResponseContainsTypeAndLanguage(int id, string language)
    {
        var name = await ReadResponseAsync<NameResponse>();
        Assert.Equal(language, name.LanguageId);
        var storedName = await FindNameAsync(id, language);
        Assert.NotNull(storedName);
        Assert.Equal(id, storedName.AddressTypeId);
        Assert.Equal(storedName.Name, name.Name);
    }
}
