using System.Net;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Messaging.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Languages.StepDefinitions;

public sealed partial class LanguagesControllerSteps
{
    [When("the client deletes language \"(.*)\"")]
    public async Task WhenClientDeletesLanguage(string languageId)
    {
        _deletedLanguageId = languageId;
        _response = await _fixture.Client.DeleteAsync($"/api/v1/Languages/{languageId}", TestAuthenticationMode.User);
    }

    [Then("the deleted language can no longer be retrieved")]
    public async Task ThenDeletedLanguageCanNoLongerBeRetrieved()
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Languages/{_deletedLanguageId}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then("the language translations were removed and its deletion event was recorded")]
    public async Task ThenLanguageTranslationsWereRemovedAndEventRecorded()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        Assert.Empty(await context.CountryNames.Where(name => name.LanguageId == _deletedLanguageId).ToListAsync());
        Assert.Empty(await context.AdministrativeAreaNames.Where(name => name.LanguageId == _deletedLanguageId).ToListAsync());
        Assert.Empty(await context.LocalityNames.Where(name => name.LanguageId == _deletedLanguageId).ToListAsync());
        Assert.Empty(await context.CurrencyNames.Where(name => name.LanguageId == _deletedLanguageId).ToListAsync());
        Assert.True(await context.CountryNames.AnyAsync(name => name.LanguageId == "en"));
        var outboxMessage = await context.OutboxMessages.SingleAsync(message => message.ExchangeName == LanguageDeleted.ExchangeName);
        using var payload = JsonDocument.Parse(outboxMessage.Payload);
        Assert.Equal(_deletedLanguageId, payload.RootElement.GetProperty("languageId").GetString());
    }
}
