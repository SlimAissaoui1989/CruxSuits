using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypes;

public sealed class AddressTypesReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private const string AddressTypesUrl = "/api/v1/AddressTypes";

    [Theory]
    [InlineData("en", "Home", "Registered Office")]
    [InlineData("fr", "Domicile", "Siège social")]
    [InlineData("ar", "المنزل", "المكتب المسجل")]
    public async Task GetAll_ReturnsActiveTypesInRequestedLanguage(string languageId, string naturalPersonName, string organisationName)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, AddressTypesUrl);
        request.Headers.TryAddWithoutValidation("Accept-Language", languageId);
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<AddressTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        Assert.Equal(3, types.Length);
        Assert.Equal(naturalPersonName, Assert.Single(types, type => type.Id == fixture.NaturalPersonAddressTypeId).Name);
        Assert.Equal(organisationName, Assert.Single(types, type => type.Id == fixture.OrganisationAddressTypeId).Name);
        Assert.DoesNotContain(types, type => type.Id == fixture.DeletedAddressTypeId);
    }

    [Theory]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    public async Task GetAll_FiltersTypesByOwnerAndIncludesSharedTypes(string personBaseType, bool naturalPerson)
    {
        using var response = await fixture.Client.GetAsync($"{AddressTypesUrl}?personBaseType={personBaseType}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<AddressTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        var expectedId = naturalPerson ? fixture.NaturalPersonAddressTypeId : fixture.OrganisationAddressTypeId;
        Assert.Equal(new[] { expectedId, fixture.SharedAddressTypeId }.Order(), types.Select(type => type.Id).Order());
        Assert.All(types, type => Assert.True(naturalPerson ? type.IsNaturalPersonAddressType : type.IsOrganisationAddressType));
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyArrayWhenNoTypesExist()
    {
        await using var emptyFixture = new PersonsIntegrationFixture(seedAddressTypes: false);
        await emptyFixture.InitializeAsync(TestContext.Current.CancellationToken);
        using var response = await emptyFixture.Client.GetAsync(AddressTypesUrl, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<AddressTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        Assert.Empty(types);
    }

    [Fact]
    public async Task GetAll_ReturnsBadRequestForUnsupportedOwnerType()
    {
        using var response = await fixture.Client.GetAsync($"{AddressTypesUrl}?personBaseType=Companies", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_IncludesTypeWithMissingRequestedTranslation()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, AddressTypesUrl);
        request.Headers.TryAddWithoutValidation("Accept-Language", "fr");
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<AddressTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        var type = Assert.Single(types, type => type.Id == fixture.SharedAddressTypeId);
        Assert.Null(type.Name);
    }

    [Theory]
    [InlineData("en", "Home")]
    [InlineData("fr", "Domicile")]
    [InlineData("ar", "المنزل")]
    public async Task GetById_ReturnsExistingTypeInRequestedLanguage(string languageId, string expectedName)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{AddressTypesUrl}/{fixture.NaturalPersonAddressTypeId}");
        request.Headers.TryAddWithoutValidation("Accept-Language", languageId);
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var type = await response.Content.ReadFromJsonAsync<AddressTypeResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(type);
        Assert.Equal(fixture.NaturalPersonAddressTypeId, type.Id);
        Assert.Equal(expectedName, type.Name);
        Assert.True(type.IsNaturalPersonAddressType);
        Assert.False(type.IsOrganisationAddressType);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForUnknownType()
    {
        using var response = await fixture.Client.GetAsync($"{AddressTypesUrl}/{int.MaxValue}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForDeletedType()
    {
        using var response = await fixture.Client.GetAsync($"{AddressTypesUrl}/{fixture.DeletedAddressTypeId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
