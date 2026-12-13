using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Currencies;

public sealed class CurrenciesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string CurrenciesUrl = "/api/v1/Currencies";
    private const string CurrencyUrl = "/api/v1/Currencies/USD";

    [Theory]
    [InlineData("en", "US Dollar")]
    [InlineData("fr", "dollar des États-Unis")]
    [InlineData("ar", "دولار أمريكي")]
    public async Task GetAll_ReturnsSeededCurrencyNamesForRequestedLanguage(string languageId, string expectedName)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, CurrenciesUrl);
        request.Headers.TryAddWithoutValidation("Accept-Language", languageId);
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var currencies = await response.Content.ReadFromJsonAsync<CurrencyResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(currencies);
        Assert.Contains(currencies, currency => currency.Id == "USD"
            && currency.NumericCode == "840"
            && currency.Name == expectedName);
    }

    [Fact]
    public async Task GetAll_ReturnsNotAcceptableWhenAllLanguagesAreExcluded()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, CurrenciesUrl);
        request.Headers.TryAddWithoutValidation("Accept-Language", "*;q=0");
        using var response = await fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotAcceptable, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsSeededCurrencyDetails()
    {
        using var response = await fixture.Client.GetAsync(CurrencyUrl, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var currency = await response.Content.ReadFromJsonAsync<CurrencyDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(currency);
        Assert.Equal("USD", currency.Id);
        Assert.Equal("840", currency.NumericCode);
        Assert.Equal("$", currency.Symbol);
        Assert.Equal('.', currency.DecimalSeparator);
        Assert.Equal((byte?)2, currency.MinorUnit);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenCurrencyDoesNotExist()
    {
        using var response = await fixture.Client.GetAsync("/api/v1/Currencies/ZZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
