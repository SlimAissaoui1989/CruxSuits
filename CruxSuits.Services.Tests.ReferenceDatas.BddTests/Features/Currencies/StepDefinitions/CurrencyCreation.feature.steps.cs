using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Currencies.StepDefinitions;

public sealed partial class CurrenciesControllerSteps
{
    [When("the client creates currency \"(.*)\" with numeric code \"(.*)\", symbol \"(.*)\", decimal separator \"(.)\" and minor unit (.*)")]
    public async Task WhenClientCreatesCurrency(string currencyId, string numericCode, string symbol, char decimalSeparator, byte minorUnit) =>
        _response = await _fixture.Client.PostAsync("/api/v1/Currencies", new
            {
                Id = currencyId,
                NumericCode = numericCode,
                Symbol = symbol,
                DecimalSeparator = decimalSeparator,
                MinorUnit = minorUnit
            },
            TestAuthenticationMode.User);

    [Then("the created currency can be retrieved with numeric code \"(.*)\"")]
    public async Task ThenCreatedCurrencyCanBeRetrieved(string numericCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var createdCurrency = JsonSerializer.Deserialize<CurrencyResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(createdCurrency);
        var currency = await _fixture.Client.GetAsJsonAsync<CurrencyDetailsResponse>(
            $"/api/v1/Currencies/{createdCurrency.Id}", TestAuthenticationMode.User);
        Assert.NotNull(currency);
        Assert.Equal(numericCode, currency.NumericCode);
    }
}
