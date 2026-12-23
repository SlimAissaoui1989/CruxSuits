using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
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

    private static string AreasUrl(string countryId) => $"/api/v1/Countries/{countryId}/AdministrativeAreas";
}
