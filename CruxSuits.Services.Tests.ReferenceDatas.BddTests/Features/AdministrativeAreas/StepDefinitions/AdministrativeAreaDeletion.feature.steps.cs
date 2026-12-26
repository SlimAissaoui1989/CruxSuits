using System.Net;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

public sealed partial class AdministrativeAreaSteps
{
    [When("the client deletes administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientDeletesArea(string code, string countryId) =>
        _response = await _fixture.Client.DeleteAsync($"{AreasUrl(countryId)}/{code}", TestAuthenticationMode.User);

    [Then("administrative area \"([^\"]*)\" in country \"([^\"]*)\" can no longer be retrieved")]
    public async Task ThenAreaCannotBeRetrieved(string code, string countryId)
    {
        using var response = await _fixture.Client.GetAsync($"{AreasUrl(countryId)}/{code}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Given("administrative area \"([^\"]*)\" in country \"([^\"]*)\" has translations")]
    public async Task GivenAreaHasTranslations(string code, string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var area = await context.AdministrativeAreas.SingleAsync(item => item.CountryId == countryId && item.Code == code);
        var localityIds = await context.Localities.Where(item => item.AdministrativeAreaId == area.Id).Select(item => item.Id).ToListAsync();
        Assert.Equal(3, await context.AdministrativeAreaNames.CountAsync(name => name.AdministrativeAreaId == area.Id));
        Assert.NotEmpty(localityIds);
        Assert.True(await context.LocalityNames.AnyAsync(name => localityIds.Contains(name.LocalityId)));
    }

    [Then("administrative area \"([^\"]*)\" and its localities have no translations")]
    public async Task ThenAreaAndLocalitiesHaveNoTranslations(string code)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var area = await context.AdministrativeAreas.IgnoreQueryFilters().SingleAsync(item => item.Code == code && item.CountryId == "TN");
        var localityIds = await context.Localities.IgnoreQueryFilters().Where(item => item.AdministrativeAreaId == area.Id).Select(item => item.Id).ToListAsync();
        Assert.Empty(await context.AdministrativeAreaNames.Where(name => name.AdministrativeAreaId == area.Id).ToListAsync());
        Assert.Empty(await context.LocalityNames.Where(name => localityIds.Contains(name.LocalityId)).ToListAsync());
        Assert.True(await context.AdministrativeAreaNames.AnyAsync(name => name.AdministrativeAreaId == "TN-TU"));
    }
}

