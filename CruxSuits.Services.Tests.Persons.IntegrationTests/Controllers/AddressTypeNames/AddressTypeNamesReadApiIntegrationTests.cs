using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypeNames;

public sealed class AddressTypeNamesReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private static string NamesUrl(int addressTypeId) => $"/api/v1/AddressTypes/{addressTypeId}/names";

    [Fact]
    public async Task GetAll_ReturnsOnlyNamesForRequestedType()
    {
        using var response = await fixture.Client.GetAsync(NamesUrl(fixture.NaturalPersonAddressTypeId), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<AddressTypeNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(3, names.Length);
        Assert.All(names, name => Assert.Equal(fixture.NaturalPersonAddressTypeId, name.AddressTypeId));
        Assert.Equal("Home", Assert.Single(names, name => name.LanguageId == "en").Name);
        Assert.Equal("Domicile", Assert.Single(names, name => name.LanguageId == "fr").Name);
        Assert.Equal("المنزل", Assert.Single(names, name => name.LanguageId == "ar").Name);
    }

    [Fact]
    public async Task GetAll_ReturnsSingleNameForTypeWithOneTranslation()
    {
        using var response = await fixture.Client.GetAsync(NamesUrl(fixture.SharedAddressTypeId), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<AddressTypeNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Single(names);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsNotFoundForMissingOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedAddressTypeId : int.MaxValue;
        using var response = await fixture.Client.GetAsync(NamesUrl(id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("en", "Home")]
    [InlineData("fr", "Domicile")]
    [InlineData("ar", "المنزل")]
    public async Task GetById_ReturnsRequestedTranslation(string languageId, string expectedName)
    {
        using var response = await fixture.Client.GetAsync(
            $"{NamesUrl(fixture.NaturalPersonAddressTypeId)}/{languageId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<AddressTypeNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal(fixture.NaturalPersonAddressTypeId, name.AddressTypeId);
        Assert.Equal(languageId, name.LanguageId);
        Assert.Equal(expectedName, name.Name);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundForMissingTranslationOrType(bool missingType)
    {
        var id = missingType ? int.MaxValue : fixture.NaturalPersonAddressTypeId;
        using var response = await fixture.Client.GetAsync($"{NamesUrl(id)}/zz", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
