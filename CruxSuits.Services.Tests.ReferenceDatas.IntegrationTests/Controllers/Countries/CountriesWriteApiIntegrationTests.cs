using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Countries;

public sealed class CountriesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CountriesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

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
        using var response = await UpdateCountryAsync("US", "TUN", "840", "USD");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsConflictWhenNumericCodeIsAssignedToAnotherCountry()
    {
        using var response = await UpdateCountryAsync("US", "USA", "788", "USD");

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
}
