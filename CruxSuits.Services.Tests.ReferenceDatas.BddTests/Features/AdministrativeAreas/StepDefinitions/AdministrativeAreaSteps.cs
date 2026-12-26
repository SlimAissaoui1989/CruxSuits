using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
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

    [Then("the administrative area response status is (.*)")]
    public async Task ThenResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(status == (int)_response.StatusCode, body);
    }

    private static string AreasUrl(string countryId) => $"/api/v1/Countries/{countryId}/AdministrativeAreas";
}
