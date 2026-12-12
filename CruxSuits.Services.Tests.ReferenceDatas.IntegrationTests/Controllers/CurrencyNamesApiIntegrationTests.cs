using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas.CurrencyName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class CurrencyNamesApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CurrencyNamesApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    [Fact]
    public async Task GetAll_ReturnsAllSeededTranslationsForCurrency()
    {
        await EnsureUsdTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/USD/names", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var names = json.RootElement.EnumerateArray().ToArray();
        Assert.Equal(3, names.Length);
        Assert.Contains(names, name =>
            name.GetProperty("LanguageId").GetString() == "en"
            && name.GetProperty("LanguageName").GetString() == "English (English)"
            && name.GetProperty("Name").GetString() == "US Dollar");
        Assert.Contains(names, name =>
            name.GetProperty("LanguageId").GetString() == "fr"
            && name.GetProperty("LanguageName").GetString() == "French (Français)"
            && name.GetProperty("Name").GetString() == "dollar des États-Unis");
        Assert.Contains(names, name =>
            name.GetProperty("LanguageId").GetString() == "ar"
            && name.GetProperty("LanguageName").GetString() == "Arabic (العربية)"
            && name.GetProperty("Name").GetString() == "دولار أمريكي");
    }

    [Theory]
    [InlineData("en", "English (English)", "US Dollar")]
    [InlineData("fr", "French (Français)", "dollar des États-Unis")]
    [InlineData("ar", "Arabic (العربية)", "دولار أمريكي")]
    public async Task GetByLanguage_ReturnsSeededTranslation(
        string languageId,
        string languageName,
        string name)
    {
        await EnsureUsdTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"/api/v1/Currencies/USD/names/{languageId}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(languageId, json.RootElement.GetProperty("LanguageId").GetString());
        Assert.Equal(languageName, json.RootElement.GetProperty("LanguageName").GetString());
        Assert.Equal(name, json.RootElement.GetProperty("Name").GetString());
    }

    [Fact]
    public async Task GetAll_ReturnsNotFoundWhenCurrencyDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/ZZZ/names", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListWhenCurrencyHasNoTranslations()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();

        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/QXZ/names", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Empty(json.RootElement.EnumerateArray());
    }

    [Fact]
    public async Task GetByLanguage_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();

        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/QXZ/names/fr", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

[Fact]
    public async Task Create_ReturnsCreatedAndPersistsTranslation()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();
        var request = new CurrencyNameRequest { LanguageId = "fr", Name = "Devise de test" };

        using var response = await _fixture.Client.PostAsJsonAsync("/api/v1/Currencies/QXZ/names", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        using var getResponse = await _fixture.Client.GetAsync(response.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        using var json = JsonDocument.Parse(await getResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(request.LanguageId, json.RootElement.GetProperty("LanguageId").GetString());
        Assert.Equal(request.Name, json.RootElement.GetProperty("Name").GetString());
    }

    [Fact]
    public async Task Create_ReturnsConflictWhenTranslationAlreadyExists()
    {
        await EnsureCurrencyTranslationExistsAsync();
        var request = new CurrencyNameRequest { LanguageId = "en", Name = "Duplicate Name" };

        using var response = await _fixture.Client.PostAsJsonAsync("/api/v1/Currencies/QXZ/names", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("ZZZ", "en", HttpStatusCode.NotFound)]
    [InlineData("USD", "zz", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsMissingCurrencyOrLanguage(string currencyId, string languageId, HttpStatusCode expectedStatus)
    {
        var request = new CurrencyNameRequest { LanguageId = languageId, Name = "Test Currency" };

        using var response = await _fixture.Client.PostAsJsonAsync($"/api/v1/Currencies/{currencyId}/names", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(expectedStatus, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Dollar2")]
    [InlineData("US-Dollar")]
    public async Task CreateAndUpdate_RejectInvalidNames(string name)
    {
        await EnsureCurrencyTranslationExistsAsync();
        var createRequest = new CurrencyNameRequest { LanguageId = "fr", Name = name };
        var updateRequest = new CurrencyNameUpdateRequest { Name = name };

        using var createResponse = await _fixture.Client.PostAsJsonAsync("/api/v1/Currencies/QXZ/names", createRequest, ApiJsonOptions, TestContext.Current.CancellationToken);
        using var updateResponse = await _fixture.Client.PutAsJsonAsync("/api/v1/Currencies/QXZ/names/en", updateRequest, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var names = await context.CurrencyNames.Where(translation => translation.CurrencyId == "QXZ").ToListAsync(TestContext.Current.CancellationToken);
        var original = Assert.Single(names);
        Assert.Equal("en", original.LanguageId);
        Assert.Equal("Test Currency", original.Name);
    }

    [Fact]
    public async Task Update_UpdatesNameAndPreservesCurrencyAndLanguage()
    {
        await EnsureCurrencyTranslationExistsAsync();
        var request = new CurrencyNameUpdateRequest
        {
            Name = "Test Currency Updated"
        };

        using var response = await _fixture.Client.PutAsJsonAsync(
            "/api/v1/Currencies/QXZ/names/en",
            request,
            ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var updated = await context.CurrencyNames.SingleAsync(name => name.CurrencyId == "QXZ" && name.LanguageId == "en", TestContext.Current.CancellationToken);
        Assert.Equal("QXZ", updated.CurrencyId);
        Assert.Equal("en", updated.LanguageId);
        Assert.Equal(request.Name, updated.Name);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();
        var request = new CurrencyNameUpdateRequest
        {
            Name = "Test Currency Updated"
        };

        using var response = await _fixture.Client.PutAsJsonAsync(
            "/api/v1/Currencies/QXZ/names/en",
            request,
            ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTranslationAndReturnsNoContent()
    {
        await EnsureCurrencyTranslationExistsAsync();

        using var response = await _fixture.Client.DeleteAsync("/api/v1/Currencies/QXZ/names/en", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Currencies/QXZ/names/en", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();

        using var response = await _fixture.Client.DeleteAsync("/api/v1/Currencies/QXZ/names/en", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task EnsureCurrencyTranslationExistsAsync()
    {
        await EnsureCurrencyWithoutTranslationsExistsAsync();
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        context.CurrencyNames.Add(new CurrencyName
        {
            CurrencyId = "QXZ",
            LanguageId = "en",
            Name = "Test Currency"
        });
        await context.SaveChangesAsync();
    }

    private async Task EnsureCurrencyWithoutTranslationsExistsAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        if (!await context.Currencies.AnyAsync(currency => currency.Id == "QXZ"))
        {
            context.Currencies.Add(new Currency
            {
                Id = "QXZ",
                NumericCode = "993"
            });
        }

        var translations = await context.CurrencyNames.Where(name => name.CurrencyId == "QXZ").ToListAsync();
        context.CurrencyNames.RemoveRange(translations);
        await context.SaveChangesAsync();
    }

    private async Task EnsureUsdTranslationsExistAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        foreach (var (language, name) in new[] { ("en", "US Dollar"), ("fr", "dollar des États-Unis"), ("ar", "دولار أمريكي") })
            if (!await context.CurrencyNames.AnyAsync(row => row.CurrencyId == "USD" && row.LanguageId == language, TestContext.Current.CancellationToken))
                context.CurrencyNames.Add(new() { CurrencyId = "USD", LanguageId = language, Name = name });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
