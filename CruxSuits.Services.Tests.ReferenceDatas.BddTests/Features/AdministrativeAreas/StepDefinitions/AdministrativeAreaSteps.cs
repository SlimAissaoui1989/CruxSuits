using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

[Binding]
public sealed partial class AdministrativeAreaSteps
{
    private ReferenceDatasBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;

    [BeforeScenario("administrativeAreas")]
    public async Task StartApi(ScenarioContext scenarioContext)
    {
        _ownsFixture = !scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new ReferenceDatasBddFixture();
            await _fixture.InitializeAsync();
        }
        else
            _fixture = await ReferenceDatasBddFixture.GetSharedAsync();
    }

    [AfterScenario("administrativeAreas")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [When("the client creates administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientCreatesArea(string code, string countryId) =>
        _response = await _fixture.Client.PostAsync(AreasUrl(countryId), new { Code = code }, TestAuthenticationMode.User);

    [When("the client lists administrative areas in country \"([^\"]*)\"")]
    public async Task WhenClientListsAreas(string countryId) =>
        _response = await _fixture.Client.GetAsync(AreasUrl(countryId), TestAuthenticationMode.User);

    [When("the client requests administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientRequestsArea(string code, string countryId) =>
        _response = await _fixture.Client.GetAsync($"{AreasUrl(countryId)}/{code}", TestAuthenticationMode.User);

    [When("the client deletes administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientDeletesArea(string code, string countryId) =>
        _response = await _fixture.Client.DeleteAsync($"{AreasUrl(countryId)}/{code}", TestAuthenticationMode.User);

    [Then("the administrative area response status is (.*)")]
    public async Task ThenResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(status == (int)_response.StatusCode, body);
    }

    [Then("the administrative area existence result is (.*)")]
    public async Task ThenResponseResultIs(bool expectedExists)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(bool.TryParse(body, out var actualExists),
            $"Expected a boolean response, but received '{body}'.");
        Assert.True(expectedExists == actualExists, body);
    }

    [Then("the administrative area response identifies \"([^\"]*)\" with code \"([^\"]*)\"")]
    public async Task ThenResponseIdentifiesArea(string id, string code)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var area = JsonSerializer.Deserialize<AdministrativeAreaResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(id, area!.Id);
        Assert.Equal(code, area.Code);
    }

    [Then("the administrative area response contains (.*) areas")]
    public async Task ThenResponseContainsAreas(int count)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var areas = JsonSerializer.Deserialize<List<AdministrativeAreaResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(count, areas!.Count);
    }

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

    private static string AreasUrl(string countryId) => $"/api/v1/Countries/{countryId}/AdministrativeAreas";
}
