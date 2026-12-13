using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Countries;

public sealed class CountriesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CountriesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GetAll_ReturnsSeededCountriesForRequestedLanguage()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Countries");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var countries = await response.Content.ReadFromJsonAsync<CountryResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(countries);
        var unitedStates = Assert.Single(countries, country => country.Id == "US");
        Assert.Equal("United States", unitedStates.Name);
        Assert.Equal("USA", unitedStates.Alpha3Code);
        Assert.Equal("840", unitedStates.NumericCode);
    }

    [Fact]
    public async Task GetAll_ReturnsNotAcceptableWhenAllLanguagesAreExcluded()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Countries");
        request.Headers.TryAddWithoutValidation("Accept-Language", "*;q=0");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }

    [Fact]
    public async Task GetPhoneCodeOptions_ReturnsSeededOptionsForRequestedLanguage()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Countries/phone-code-options");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var options = await response.Content.ReadFromJsonAsync<CountryPhoneCodeResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(options);
        var unitedStates = Assert.Single(options, option => option.Id == "US");
        Assert.Equal("United States", unitedStates.Name);
        Assert.Equal("+1", unitedStates.PhoneCode);
    }

    [Theory]
    [InlineData("US", true)]
    [InlineData("ZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Countries/{id}/exists", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetById_ReturnsSeededCountryDetails()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/US", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var country = await response.Content.ReadFromJsonAsync<CountryDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(country);
        Assert.Equal("US", country.Id);
        Assert.Equal("USA", country.Alpha3Code);
        Assert.Equal("840", country.NumericCode);
        Assert.Equal("USD", country.CurrencyId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenCountryDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/ZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
