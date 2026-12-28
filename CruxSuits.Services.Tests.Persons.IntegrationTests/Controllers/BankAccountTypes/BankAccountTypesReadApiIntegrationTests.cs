using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypes;

public sealed class BankAccountTypesReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private const string Url = "/api/v1/BankAccountTypes";

    [Theory]
    [InlineData("en", "Personal account")]
    [InlineData("fr", "Compte personnel")]
    [InlineData("ar", "حساب شخصي")]
    public async Task GetById_ReturnsRequestedTranslation(string language, string expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}/{fixture.NaturalPersonBankAccountTypeId}");
        request.Headers.TryAddWithoutValidation("Accept-Language", language);
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var type = await response.Content.ReadFromJsonAsync<BankAccountTypeResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(type);
        Assert.Equal(fixture.NaturalPersonBankAccountTypeId, type.Id);
        Assert.Equal(expected, type.Name);
        Assert.True(type.IsNaturalPersonBankAccountType);
        Assert.False(type.IsOrganisationBankAccountType);
    }

    [Theory]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    public async Task GetAll_FiltersByOwnerAndIncludesSharedTypes(string owner, bool naturalPerson)
    {
        using var response = await fixture.Client.GetAsync($"{Url}?personBaseType={owner}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<BankAccountTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        var expected = naturalPerson ? fixture.NaturalPersonBankAccountTypeId : fixture.OrganisationBankAccountTypeId;
        Assert.Equal(new[] { expected, fixture.SharedBankAccountTypeId }.Order(), types.Select(type => type.Id).Order());
        Assert.All(types, type => Assert.True(naturalPerson ? type.IsNaturalPersonBankAccountType : type.IsOrganisationBankAccountType));
    }

    [Fact]
    public async Task GetAll_ReturnsLocalizedNamesAndExcludesDeletedTypes()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, Url);
        request.Headers.TryAddWithoutValidation("Accept-Language", "fr");
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var types = await response.Content.ReadFromJsonAsync<BankAccountTypeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(types);
        Assert.DoesNotContain(types, type => type.Id == fixture.DeletedBankAccountTypeId);
        Assert.Equal("Compte personnel", Assert.Single(types, type => type.Id == fixture.NaturalPersonBankAccountTypeId).Name);
        Assert.Null(Assert.Single(types, type => type.Id == fixture.SharedBankAccountTypeId).Name);
    }

    [Fact]
    public async Task GetAll_ReturnsBadRequestForUnsupportedOwner()
    {
        using var response = await fixture.Client.GetAsync($"{Url}?personBaseType=Companies", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundForUnknownOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedBankAccountTypeId : int.MaxValue;
        using var response = await fixture.Client.GetAsync($"{Url}/{id}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
