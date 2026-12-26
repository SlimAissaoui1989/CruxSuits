using System.Net;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypeNames;

public sealed class AddressTypeNamesWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private static string NamesUrl(int id) => $"/api/v1/AddressTypes/{id}/names";

    [Fact]
    public async Task Create_ReturnsConflictForExistingLanguage()
    {
        var id = fixture.SharedAddressTypeId;
        using var response = await fixture.Client.PostAsync(NamesUrl(id),
            new AddressTypeNameRequest { LanguageId = "en", Name = "Another name" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var saved = await fixture.Client.GetAsJsonAsync<AddressTypeNameResponse>($"{NamesUrl(id)}/en", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal("Shared address", saved.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsNotFoundForMissingOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedAddressTypeId : int.MaxValue;
        using var response = await fixture.Client.PostAsync(NamesUrl(id),
            new AddressTypeNameRequest { LanguageId = "fr", Name = "Domicile" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("zz", "Name")]
    [InlineData("fr", "")]
    [InlineData("fr", "   ")]
    public async Task Create_ReturnsBadRequestForInvalidLanguageOrName(string languageId, string name)
    {
        using var response = await fixture.Client.PostAsync(NamesUrl(fixture.SharedAddressTypeId),
            new AddressTypeNameRequest { LanguageId = languageId, Name = name }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestForBlankName()
    {
        using var response = await fixture.Client.PutAsync($"{NamesUrl(fixture.SharedAddressTypeId)}/en",
            new UpdateAddressTypeNameRequest { Name = "   " }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.SharedAddressTypeId;
        using var response = await fixture.Client.PutAsync($"{NamesUrl(id)}/fr",
            new UpdateAddressTypeNameRequest { Name = "Updated" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Remove_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.SharedAddressTypeId;
        using var response = await fixture.Client.DeleteAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
