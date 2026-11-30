using System.Net.Http.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.LocalityNames.StepDefinitions;

public sealed partial class LocalityNamesSteps
{
    [When(@"^the service requests the locality name value for ""([^""]+)"" in ""([^""]+)""$")]
    public async Task WhenServiceRequestsNameValue(string id, string languageId)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync($"/api/v1/Localities/{id}/names/{languageId}/value");
    }

    [Then(@"^the locality name value status is (\d+)$")]
    public void ThenNameValueStatusIs(int status) => Assert.Equal(status, (int)_response!.StatusCode);

    [Then(@"^the locality name value is ""([^""]+)""$")]
    public async Task ThenNameValueIs(string expected) =>
        Assert.Equal(expected, await _response!.Content.ReadFromJsonAsync<string>());
}
