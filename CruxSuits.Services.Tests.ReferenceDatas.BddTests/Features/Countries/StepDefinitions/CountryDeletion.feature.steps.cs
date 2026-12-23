using System.Net;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [Given("country \"([^\"]*)\" has an unrelated administrative area and locality")]
    public async Task GivenUnrelatedHierarchy(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var areaId = $"{countryId}-QA";
        context.AddRange(
            new AdministrativeArea { Id = areaId, CountryId = countryId, Code = "QA" },
            new Locality { Id = $"{areaId}-QAA", AdministrativeAreaId = areaId, Code = "QAA" },
            new CountryName { CountryId = countryId, LanguageId = "en", Name = "Testland", Nationality = "Testlander" });
        await context.SaveChangesAsync();
    }

    [Then("country \"([^\"]*)\" and its (.*) areas and (.*) localities retain their rows with deletion audit metadata")]
    public async Task ThenHierarchyHasDeletionAudit(string countryId, int areaCount, int localityCount)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var country = await context.Countries.IgnoreQueryFilters().SingleAsync(item => item.Id == countryId);
        var areas = await context.AdministrativeAreas.IgnoreQueryFilters().Where(item => item.CountryId == countryId).ToListAsync();
        var areaIds = areas.Select(area => area.Id).ToList();
        var localities = await context.Localities.IgnoreQueryFilters().Where(item => areaIds.Contains(item.AdministrativeAreaId)).ToListAsync();

        Assert.True(country.IsDeleted);
        Assert.NotNull(country.DeletedDate);
        Assert.Equal(areaCount, areas.Count);
        Assert.Equal(localityCount, localities.Count);
        Assert.All(areas.Cast<CruxIT.Library.DataToolkit.EntityFramework.BaseTypes.SoftDeleteEntity<string>>().Concat(localities), item =>
        {
            Assert.True(item.IsDeleted);
            Assert.NotNull(item.DeletedDate);
            Assert.Equal(country.DeletedUserId, item.DeletedUserId);
            Assert.Equal(country.DeletedUserName, item.DeletedUserName);
        });
        Assert.Empty(await context.CountryNames.Where(name => name.CountryId == countryId).ToListAsync());
        Assert.Empty(await context.AdministrativeAreaNames.Where(name => areaIds.Contains(name.AdministrativeAreaId)).ToListAsync());
        Assert.Empty(await context.LocalityNames.Where(name => localities.Select(item => item.Id).Contains(name.LocalityId)).ToListAsync());
    }

    [Then("country \"([^\"]*)\" and its area and locality remain active")]
    public async Task ThenUnrelatedHierarchyRemainsActive(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var areaId = $"{countryId}-QA";
        Assert.True(await context.Countries.AnyAsync(item => item.Id == countryId));
        Assert.True(await context.AdministrativeAreas.AnyAsync(item => item.Id == areaId));
        Assert.True(await context.Localities.AnyAsync(item => item.Id == $"{areaId}-QAA"));
        Assert.True(await context.CountryNames.AnyAsync(name => name.CountryId == countryId && name.LanguageId == "en"));
    }

    [Given("the test-only country \"(.*)\" exists")]
    public async Task GivenTestOnlyCountryExists(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        await context.Countries.AddAsync(new Country
        {
            Id = countryId,
            Alpha3Code = "QXZ",
            NumericCode = "997",
            PhoneCode = "+999",
            CurrencyId = "USD",
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        });
        await context.SaveChangesAsync();
    }

    [Given("country \"([^\"]*)\" has a test translation")]
    public async Task GivenCountryHasTestTranslation(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        context.CountryNames.Add(new CountryName { CountryId = countryId, LanguageId = "en", Name = "Testland", Nationality = "Testlander" });
        await context.SaveChangesAsync();
    }

    [When("the client deletes country \"(.*)\"")]
    public async Task WhenClientDeletesCountry(string countryId)
    {
        _deletedCountryId = countryId;
        _response = await _fixture.Client.DeleteAsync($"/api/v1/Countries/{countryId}", TestAuthenticationMode.User);
    }

    [Then("the deleted country can no longer be retrieved")]
    public async Task ThenDeletedCountryCanNoLongerBeRetrieved()
    {
        using var detailsResponse = await _fixture.Client.GetAsync($"/api/v1/Countries/{_deletedCountryId}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, detailsResponse.StatusCode);
    }

    [Then("country \"([^\"]*)\" has no translations while \"([^\"]*)\" retains its translations")]
    public async Task ThenCountryNamesWereRemoved(string deletedCountryId, string retainedCountryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        Assert.Empty(await context.CountryNames.Where(name => name.CountryId == deletedCountryId).ToListAsync());
        Assert.True(await context.CountryNames.AnyAsync(name => name.CountryId == retainedCountryId));
    }
}
