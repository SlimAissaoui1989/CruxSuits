using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypeNames;

public sealed class BankAccountTypeNamesReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private static string NamesUrl(int id) => $"/api/v1/BankAccountTypes/{id}/names";

    [Fact]
    public async Task GetAll_ReturnsOnlyNamesForRequestedType()
    {
        var id = fixture.NaturalPersonBankAccountTypeId;
        using var response = await fixture.Client.GetAsync(NamesUrl(id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<BankAccountTypeNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(3, names.Length);
        Assert.All(names, name => Assert.Equal(id, name.BankAccountTypeId));
        Assert.Equal("Personal account", Assert.Single(names, name => name.LanguageId == "en").Name);
        Assert.Equal("Compte personnel", Assert.Single(names, name => name.LanguageId == "fr").Name);
        Assert.Equal("حساب شخصي", Assert.Single(names, name => name.LanguageId == "ar").Name);
    }

    [Theory]
    [InlineData("en", "Personal account")]
    [InlineData("fr", "Compte personnel")]
    [InlineData("ar", "حساب شخصي")]
    public async Task GetById_ReturnsRequestedTranslation(string languageId, string expectedName)
    {
        var id = fixture.NaturalPersonBankAccountTypeId;
        using var response = await fixture.Client.GetAsync($"{NamesUrl(id)}/{languageId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<BankAccountTypeNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal(id, name.BankAccountTypeId);
        Assert.Equal(languageId, name.LanguageId);
        Assert.Equal(expectedName, name.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsNotFoundForMissingOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedBankAccountTypeId : int.MaxValue;
        using var response = await fixture.Client.GetAsync(NamesUrl(id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.NaturalPersonBankAccountTypeId;
        using var response = await fixture.Client.GetAsync($"{NamesUrl(id)}/zz", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
