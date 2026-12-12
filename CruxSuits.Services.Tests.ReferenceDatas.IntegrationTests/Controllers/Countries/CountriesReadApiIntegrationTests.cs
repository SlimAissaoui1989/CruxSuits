using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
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
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Expected GetAll to return 200 OK but received {(int)response.StatusCode}: {responseBody}");
        using var json = JsonDocument.Parse(responseBody);
        var countries = json.RootElement.EnumerateArray().ToArray();
        var unitedStates = Assert.Single(countries, country => country.GetProperty("Id").GetString() == "US");
        Assert.Equal("United States", unitedStates.GetProperty("Name").GetString());
        Assert.Equal("USA", unitedStates.GetProperty("Alpha3Code").GetString());
        Assert.Equal("840", unitedStates.GetProperty("NumericCode").GetString());
    }

    [Fact]
    public async Task GetAll_ReturnsNotAcceptableWhenAllLanguagesAreExcluded()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Countries");
        request.Headers.TryAddWithoutValidation("Accept-Language", "*;q=0");
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }

    [Fact]
    public async Task GetPhoneCodeOptions_ReturnsSeededOptionsForRequestedLanguage()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Countries/phone-code-options");
        request.Headers.TryAddWithoutValidation("Accept-Language", "en");
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Expected GetPhoneCodeOptions to return 200 OK but received {(int)response.StatusCode}: {responseBody}");
        using var json = JsonDocument.Parse(responseBody);
        var options = json.RootElement.EnumerateArray().ToArray();
        var unitedStates = Assert.Single(options, option => option.GetProperty("Id").GetString() == "US");
        Assert.Equal("United States", unitedStates.GetProperty("Name").GetString());
        Assert.Equal("+1", unitedStates.GetProperty("PhoneCode").GetString());
    }

    [InlineData("US", true)]
    [InlineData("ZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Countries/{id}/exists", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetById_ReturnsSeededCountryDetails()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/US", TestContext.Current.CancellationToken);

        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Expected GetById to return 200 OK but received {(int)response.StatusCode}: {responseBody}");
        using var json = JsonDocument.Parse(responseBody);
        Assert.Equal("US", json.RootElement.GetProperty("Id").GetString());
        Assert.Equal("USA", json.RootElement.GetProperty("Alpha3Code").GetString());
        Assert.Equal("840", json.RootElement.GetProperty("NumericCode").GetString());
        Assert.Equal("USD", json.RootElement.GetProperty("CurrencyId").GetString());
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenCountryDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/ZZ", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
