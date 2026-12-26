using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypeNames.StepDefinitions;

public sealed partial class AddressTypeNameSteps
{
    private int _deletedTypeId;
    private string _deletedLanguage = "";

    [When(@"^the client deletes the translation for address type (\d+) and language ""([^""]+)""$")]
    public async Task WhenClientDeletesTranslation(int id, string language)
    {
        _deletedTypeId = id;
        _deletedLanguage = language;
        _response = await Client.DeleteAsync(NameUrl(id, language), TestAuthenticationMode.User);
    }

    [Then("the translation no longer exists")]
    public async Task ThenTranslationNoLongerExists() =>
        Assert.Null(await FindNameAsync(_deletedTypeId, _deletedLanguage));
}
