using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Currencies;

public sealed class CurrenciesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Create_ReturnsCreatedAndPersistsCurrency()
    {
        var request = new CurrencyRequest
        {
            Id = "QX",
            NumericCode = "997",
            Symbol = "¤",
            DecimalSeparator = ',',
            MinorUnit = 0
        };

        using var response = await _fixture.Client.PostAsync("/api/v1/Currencies", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/v1/Currencies/QX", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);
        var created = await response.Content.ReadFromJsonAsync<CurrencyResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal(("QX", "997"), (created.Id, created.NumericCode));

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Currencies/QX", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var currency = await getResponse.Content.ReadFromJsonAsync<CurrencyDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(currency);
        Assert.Equal(("QX", "997", "¤", ','), (currency.Id, currency.NumericCode, currency.Symbol, currency.DecimalSeparator));
        Assert.Equal((byte?)0, currency.MinorUnit);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsCurrencyChanges()
    {
        var request = new UpdateCurrencyRequest
        {
            NumericCode = "789",
            Symbol = "T$",
            DecimalSeparator = ',',
            MinorUnit = 3
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Currencies/TND", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Currencies/TND", TestAuthenticationMode.User);
        var currency = await getResponse.Content.ReadFromJsonAsync<CurrencyDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(currency);
        Assert.Equal(("TND", "789", "T$", ','), (currency.Id, currency.NumericCode, currency.Symbol, currency.DecimalSeparator));
        Assert.Equal((byte?)3, currency.MinorUnit);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndDeletesCurrency()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Currencies/TND", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Currencies/TND", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
