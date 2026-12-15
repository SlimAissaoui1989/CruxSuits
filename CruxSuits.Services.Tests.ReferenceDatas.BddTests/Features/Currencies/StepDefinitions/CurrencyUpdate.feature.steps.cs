using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Currencies.StepDefinitions;

public sealed partial class CurrenciesControllerSteps
{
    [When("the client updates currency \"(.*)\" with numeric code \"(.*)\", symbol \"(.*)\", decimal separator \"(.)\" and minor unit (.*)")]
    public Task WhenClientUpdatesCurrency(string currencyId, string numericCode, string symbol, char decimalSeparator, byte minorUnit) =>
        SendAsync(HttpMethod.Put, $"/api/v1/Currencies/{currencyId}", new
        {
            NumericCode = numericCode,
            Symbol = symbol,
            DecimalSeparator = decimalSeparator,
            MinorUnit = minorUnit
        });

    [Then("the updated currency details contain id \"(.*)\", numeric code \"(.*)\", symbol \"(.*)\", decimal separator \"(.)\" and minor unit (.*)")]
    public async Task ThenUpdatedCurrencyDetailsContainFields(string currencyId, string numericCode, string symbol, char decimalSeparator, byte minorUnit)
    {
        Assert.Empty(await _response!.Content.ReadAsStringAsync());
        var currency = await _fixture.Client.GetAsJsonAsync<CurrencyDetailsResponse>(
            $"/api/v1/Currencies/{currencyId}", TestAuthenticationMode.User);
        Assert.NotNull(currency);
        Assert.Equal(currencyId, currency.Id);
        Assert.Equal(numericCode, currency.NumericCode);
        Assert.Equal(symbol, currency.Symbol);
        Assert.Equal(decimalSeparator, currency.DecimalSeparator);
        Assert.Equal(minorUnit, currency.MinorUnit);
    }
}
