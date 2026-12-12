using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class CountriesApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CountriesApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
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


    [Fact]
    public async Task Create_ReturnsConflictWhenNumericCodeIsAlreadyAssigned()
    {
        using var response = await CreateCountryAsync("QV", "QVX", "840", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("1S", "USA", "840")]
    [InlineData("QV", "US1", "840")]
    [InlineData("QW", "QWX", "84A")]
    public async Task Create_ReturnsBadRequestWhenCountryCodeFormatIsInvalid(string id, string alpha3Code, string numericCode)
    {
        using var response = await CreateCountryAsync(id, alpha3Code, numericCode, "USD");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("ZZZ")]
    public async Task Create_ReturnsBadRequestWhenCurrencyIsMissingOrUnknown(string currencyId)
    {
        using var response = await CreateCountryAsync("QV", "QVX", "995", currencyId);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsConflictWhenCountryIdAlreadyExists()
    {
        using var response = await CreateCountryAsync("US", "QVS", "995", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsConflictWhenAlpha3CodeIsAlreadyAssigned()
    {
        using var response = await CreateCountryAsync("QV", "USA", "995", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenCountryDoesNotExist()
    {
        var request = new
        {
            Alpha3Code = "ZZZ",
            NumericCode = "998",
            PhoneCode = "+998",
            CurrencyId = "USD"
        };
        using var response = await _fixture.Client.PutAsJsonAsync(
            "/api/v1/Countries/ZZ",
            request,
            new JsonSerializerOptions { PropertyNamingPolicy = null }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("US1", "840", "USD")]
    [InlineData("USA", "84A", "USD")]
    [InlineData("USA", "840", " ")]
    [InlineData("USA", "840", "ZZZ")]
    public async Task Update_ReturnsBadRequestWhenCountryDataIsInvalid(string alpha3Code, string numericCode, string currencyId)
    {
        using var response = await UpdateCountryAsync("US", alpha3Code, numericCode, currencyId);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsConflictWhenAlpha3CodeIsAssignedToAnotherCountry()
    {
        using var response = await UpdateCountryAsync("US", "CAN", "840", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsConflictWhenNumericCodeIsAssignedToAnotherCountry()
    {
        using var response = await UpdateCountryAsync("US", "USA", "124", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenCountryDoesNotExist()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Countries/ZZ", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private Task<HttpResponseMessage> CreateCountryAsync(string id, string alpha3Code, string numericCode, string currencyId) =>
            _fixture.Client.PostAsJsonAsync(
                "/api/v1/Countries",
                new { Id = id, Alpha3Code = alpha3Code, NumericCode = numericCode, PhoneCode = "+999", CurrencyId = currencyId },
                new JsonSerializerOptions { PropertyNamingPolicy = null }, TestContext.Current.CancellationToken);

    private Task<HttpResponseMessage> UpdateCountryAsync(string id, string alpha3Code, string numericCode, string currencyId) =>
        _fixture.Client.PutAsJsonAsync(
            $"/api/v1/Countries/{id}",
            new { Alpha3Code = alpha3Code, NumericCode = numericCode, PhoneCode = "+999", CurrencyId = currencyId },
            new JsonSerializerOptions { PropertyNamingPolicy = null }, TestContext.Current.CancellationToken);


    [Fact]
    public async Task Create_CreatesCountryAndReturnsCreatedAtGetById()
    {
        var request = new
        {
            Id = "QX",
            Alpha3Code = "QXZ",
            NumericCode = "997",
            PhoneCode = "+999",
            CurrencyId = "USD"
        };

        using var response = await _fixture.Client.PostAsJsonAsync(
            "/api/v1/Countries",
            request,
            new JsonSerializerOptions { PropertyNamingPolicy = null },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/v1/Countries/QX", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Countries/QX", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsCountryChanges()
    {
        using var response = await _fixture.Client.PutAsJsonAsync(
            "/api/v1/Countries/US",
            new { Alpha3Code = "USA", NumericCode = "840", PhoneCode = "+1999", CurrencyId = "USD" },
            new JsonSerializerOptions { PropertyNamingPolicy = null },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Countries/US", TestContext.Current.CancellationToken);
        using var json = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("+1999", json.RootElement.GetProperty("PhoneCode").GetString());
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndDeletesCountry()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Countries/US", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Countries/US/exists", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

}
