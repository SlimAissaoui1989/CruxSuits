using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Countries;

public sealed class CountriesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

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

        using var response = await _fixture.Client.PostAsync(
            "/api/v1/Countries",
            request,
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/v1/Countries/QX", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Countries/QX", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsCountryChanges()
    {
        using var response = await _fixture.Client.PutAsync(
            "/api/v1/Countries/US",
            new { Alpha3Code = "USA", NumericCode = "840", PhoneCode = "+1999", CurrencyId = "USD" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Countries/US", TestAuthenticationMode.User);
        var country = await getResponse.Content.ReadFromJsonAsync<CountryDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(country);
        Assert.Equal("+1999", country.PhoneCode);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndDeletesCountry()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Countries/US", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Countries/US/exists", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }
}
