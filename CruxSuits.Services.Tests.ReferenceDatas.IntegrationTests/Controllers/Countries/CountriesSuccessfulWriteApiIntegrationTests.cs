using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Countries;

public sealed class CountriesSuccessfulWriteApiIntegrationTests : IAsyncLifetime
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
