using System.Net;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypeNames;

public sealed class BankAccountTypeNamesWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private static string NamesUrl(int id) => $"/api/v1/BankAccountTypes/{id}/names";

    [Fact]
    public async Task Create_ReturnsConflictForExistingLanguage()
    {
        var id = fixture.SharedBankAccountTypeId;
        using var response = await fixture.Client.PostAsync(NamesUrl(id),
            new BankAccountTypeNameRequest { LanguageId = "en", Name = "Another name" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var saved = await fixture.Client.GetAsJsonAsync<BankAccountTypeNameResponse>($"{NamesUrl(id)}/en", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal("Shared account", saved.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsNotFoundForMissingOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedBankAccountTypeId : int.MaxValue;
        using var response = await fixture.Client.PostAsync(NamesUrl(id),
            new BankAccountTypeNameRequest { LanguageId = "fr", Name = "Compte" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("zz", "Name")]
    [InlineData("fr", "")]
    [InlineData("fr", "   ")]
    public async Task Create_ReturnsBadRequestForInvalidLanguageOrName(string languageId, string name)
    {
        using var response = await fixture.Client.PostAsync(NamesUrl(fixture.SharedBankAccountTypeId),
            new BankAccountTypeNameRequest { LanguageId = languageId, Name = name }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsBadRequestForNameLongerThan250Characters()
    {
        using var response = await fixture.Client.PostAsync(NamesUrl(fixture.SharedBankAccountTypeId),
            new BankAccountTypeNameRequest { LanguageId = "fr", Name = new string('a', 251) }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestForBlankName()
    {
        using var response = await fixture.Client.PutAsync($"{NamesUrl(fixture.SharedBankAccountTypeId)}/en",
            new UpdateBankAccountTypeNameRequest { Name = "   " }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.SharedBankAccountTypeId;
        using var response = await fixture.Client.PutAsync($"{NamesUrl(id)}/fr",
            new UpdateBankAccountTypeNameRequest { Name = "Updated" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Remove_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.SharedBankAccountTypeId;
        using var response = await fixture.Client.DeleteAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
