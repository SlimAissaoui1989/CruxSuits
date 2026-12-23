using System.Net;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    [Given("locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\" has translations")]
    public async Task GivenLocalityHasTranslations(string code, string countryId, string areaCode)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var locality = await context.Localities.SingleAsync(item => item.Code == code && item.AdministrativeAreaId == $"{countryId}-{areaCode}");
        Assert.Equal(3, await context.LocalityNames.CountAsync(name => name.LocalityId == locality.Id));
    }

    [When("the client deletes locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientDeletesLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}", TestAuthenticationMode.User);

    [Then("locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\" can no longer be retrieved")]
    public async Task ThenDeletedLocalityCannotBeRetrieved(string code, string countryId, string areaCode)
    {
        using var response = await _fixture.Client.GetAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then("locality \"([^\"]*)\" has no translations")]
    public async Task ThenLocalityHasNoTranslations(string code)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var localityId = $"TN-TU-{code}";
        Assert.Empty(await context.LocalityNames.Where(name => name.LocalityId == localityId).ToListAsync());
        Assert.True(await context.LocalityNames.AnyAsync(name => name.LocalityId == "TN-SF-SFX"));
    }
}
