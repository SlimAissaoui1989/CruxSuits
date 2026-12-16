using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Repositories;

public sealed class CurrencyRepositoryTests
{
    [Fact]
    public async Task Numeric_code_assignment_excludes_the_current_currency()
    {
        using var fixture = new CurrencyRepositoryFixture();
        var currency = new Currency { Id = "USD", NumericCode = "840" };
        fixture.Context.Currencies.Add(currency);
        await fixture.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.False(await fixture.Repository.IsNumericCodeAssignedToAnotherCurrencyAsync(
            currency.Id, currency.NumericCode, TestContext.Current.CancellationToken));
        Assert.True(await fixture.Repository.IsNumericCodeAssignedToAnotherCurrencyAsync(
            "OTHER", currency.NumericCode, TestContext.Current.CancellationToken));
    }

    #region GetAllLocalizedAsync

    // Success case: verifies GetAllLocalizedAsync returns localized name and currency codes when translation exists;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAllLocalizedAsync_WhenTranslationExists_ReturnsLocalizedNameAndCurrencyCodes()
    {
        using var fixture = new CurrencyRepositoryFixture();
        await fixture.AddCurrencyAsync("QXZ", "998", ("fr", "Devise de test"));

        var currencies = await fixture.Repository.GetAllLocalizedAsync<CurrencyResponse>("fr", TestContext.Current.CancellationToken);

        var currency = Assert.Single(currencies, item => item.Id == "QXZ");
        Assert.Equal("Devise de test", currency.Name);
        Assert.Equal("998", currency.NumericCode);
    }

    // Success case: verifies GetAllLocalizedAsync uses unknown name when translation is missing;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAllLocalizedAsync_WhenTranslationIsMissing_UsesUnknownName()
    {
        using var fixture = new CurrencyRepositoryFixture();
        await fixture.AddCurrencyAsync("QXZ", "998", ("en", "Test currency"));

        var currencies = await fixture.Repository.GetAllLocalizedAsync<CurrencyResponse>("fr", TestContext.Current.CancellationToken);

        var currency = Assert.Single(currencies, item => item.Id == "QXZ");
        Assert.Equal("Unknown", currency.Name);
        Assert.Equal("998", currency.NumericCode);
    }

    #endregion
}
