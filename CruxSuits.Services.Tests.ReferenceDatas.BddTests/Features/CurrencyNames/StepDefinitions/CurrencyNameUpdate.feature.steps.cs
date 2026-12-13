using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.CurrencyName;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.CurrencyNames.StepDefinitions;

public sealed partial class CurrencyNamesSteps
{
    private string _updateCurrencyId = null!;
    private string _updateLanguageId = null!;
    private string _expectedUpdatedName = null!;

    [Given("currency \"(.*)\" has the following translation:")]
    public async Task GivenCurrencyHasTranslation(string currencyId, Table translations)
    {
        var row = translations.Rows.Single();
        _updateCurrencyId = currencyId;
        _updateLanguageId = row["Language"];
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var translation = await context.CurrencyNames.SingleOrDefaultAsync(name =>
            name.CurrencyId == currencyId && name.LanguageId == _updateLanguageId);

        Assert.NotNull(translation);
        translation.Name = row["Name"];
        await context.SaveChangesAsync();
    }

    [When("the client updates the translation with:")]
    public async Task WhenClientUpdatesTranslation(Table updates)
    {
        var row = updates.Rows.Single();
        _expectedUpdatedName = row["Name"];
        _response = await _fixture.Client.PutAsync(
            $"/api/v1/Currencies/{_updateCurrencyId}/names/{_updateLanguageId}",
            new { Name = _expectedUpdatedName },
            TestAuthenticationMode.User);
    }

    [When("the client updates the translation for currency \"(.*)\" and language \"(.*)\"")]
    public async Task WhenClientUpdatesMissingTranslation(string currencyId, string languageId)
    {
        _updateCurrencyId = currencyId;
        _updateLanguageId = languageId;
        _response = await _fixture.Client.PutAsync(
            $"/api/v1/Currencies/{currencyId}/names/{languageId}",
            new { Name = "Updated name" },
            TestAuthenticationMode.User);
    }

    [Then("the updated currency name can be retrieved")]
    public async Task ThenUpdatedCurrencyNameCanBeRetrieved()
    {
        Assert.Empty(await _response!.Content.ReadAsStringAsync());
        using var response = await _fixture.Client.GetAsync($"/api/v1/Currencies/{_updateCurrencyId}/names/{_updateLanguageId}", TestAuthenticationMode.User);
        response.EnsureSuccessStatusCode();
        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(_expectedUpdatedName,
            JsonSerializer.Deserialize<CurrencyNameResponse>(responseBody, JsonSerializerOptions.Web)!.Name);
    }

    [Then("the currency and language remain unchanged")]
    public async Task ThenCurrencyAndLanguageRemainUnchanged()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var updated = await context.CurrencyNames.SingleAsync(name =>
            name.CurrencyId == _updateCurrencyId && name.LanguageId == _updateLanguageId);
        Assert.Equal(_updateCurrencyId, updated.CurrencyId);
        Assert.Equal(_updateLanguageId, updated.LanguageId);
    }
}
