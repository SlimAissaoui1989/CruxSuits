using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypeNames.StepDefinitions;

public sealed partial class AddressTypeNameSteps
{
    private string? _storedName;

    [Given("address type 4 exists")]
    public Task GivenAddressTypeFourExists() => PrepareTypeAsync(4);

    [Given(@"^no translation exists for address type 4 in language ""([^""]+)""$")]
    public Task GivenNoTranslationForAddressTypeFour(string language) => PrepareTypeAsync(4);

    [Given(@"^address type 4 already has a translation in language ""([^""]+)""$")]
    public Task GivenAddressTypeFourHasTranslation(string language) => SeedNameAsync(4, language, "Home");

    [Given(@"^address type (\d+) does not exist$")]
    public async Task GivenAddressTypeDoesNotExist(int id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        Assert.False(await context.AddressTypes.IgnoreQueryFilters().AnyAsync(value => value.Id == id, CancellationToken));
    }

    [When(@"^the client creates an address type name ""([^""]+)"" in language ""([^""]+)""$")]
    public Task WhenClientCreatesName(string name, string language)
    {
        return CreateNameAsync(4, language, name);
    }

    [When(@"^the client creates another translation for address type 4 in language ""([^""]+)""$")]
    public Task WhenClientCreatesDuplicate(string language) => CreateNameAsync(4, language, "Another name");

    [When(@"^the client creates a translation for address type (\d+)$")]
    public Task WhenClientCreatesForMissingType(int id) => CreateNameAsync(id, "en", "Home");

    [When(@"^the client creates a translation for language ""([^""]+)""$")]
    public Task WhenClientCreatesForLanguage(string language) => CreateNameAsync(4, language, "Home");

    [When(@"^the client creates an address type name with a (blank|whitespace-only) ""([^""]+)""$")]
    public Task WhenClientCreatesInvalidName(string condition, string field) =>
        CreateNameAsync(4, "en", condition == "blank" ? "" : "   ");

    [Then(@"^the address type name is stored for address type (\d+) and language ""([^""]+)""$")]
    public async Task ThenNameIsStored(int id, string language)
    {
        var name = await FindNameAsync(id, language);
        Assert.NotNull(name);
        Assert.Equal(id, name.AddressTypeId);
        Assert.Equal(language, name.LanguageId);
        _storedName = name.Name;
    }

    [Then(@"^the stored name is ""([^""]+)""$")]
    public void ThenStoredNameIs(string name) => Assert.Equal(name, _storedName);

    private async Task CreateNameAsync(int id, string language, string name) =>
        _response = await Client.PostAsync(NamesUrl(id), new { LanguageId = language, Name = name }, TestAuthenticationMode.User);
}
