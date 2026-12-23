using System.Net;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Currencies.StepDefinitions;

public sealed partial class CurrenciesControllerSteps
{
    [Given("currency \"([^\"]*)\" has a test translation")]
    public async Task GivenCurrencyHasTestTranslation(string currencyId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        context.CurrencyNames.Add(new CurrencyName { CurrencyId = currencyId, LanguageId = "en", Name = "Test currency" });
        await context.SaveChangesAsync();
    }

    [When("the client deletes currency \"(.*)\"")]
    public async Task WhenClientDeletesCurrency(string currencyId)
    {
        _deletedCurrencyId = currencyId;
        _response = await _fixture.Client.DeleteAsync($"/api/v1/Currencies/{currencyId}", TestAuthenticationMode.User);
    }

    [Then("the deleted currency can no longer be retrieved")]
    public async Task ThenDeletedCurrencyCanNoLongerBeRetrieved()
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Currencies/{_deletedCurrencyId}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then("currency \"([^\"]*)\" has no translations while \"([^\"]*)\" retains its translations")]
    public async Task ThenDeletedCurrencyHasNoNames(string deletedCurrencyId, string retainedCurrencyId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        Assert.Empty(await context.CurrencyNames.Where(name => name.CurrencyId == deletedCurrencyId).ToListAsync());
        Assert.True(await context.CurrencyNames.AnyAsync(name => name.CurrencyId == retainedCurrencyId));
    }
}
