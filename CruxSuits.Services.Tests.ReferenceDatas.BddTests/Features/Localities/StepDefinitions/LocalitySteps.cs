using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

[Binding]
public sealed partial class LocalitySteps
{
    private ReferenceDatasBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;

    [BeforeScenario("localities")]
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

    [AfterScenario("localities")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Then("the locality response status is (.*)")]
    public async Task ThenResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(status == (int)_response.StatusCode, body);
    }

    private static string LocalitiesUrl(string countryId, string areaCode) => $"/api/v1/Countries/{countryId}/AdministrativeAreas/{areaCode}/Localities";
}
