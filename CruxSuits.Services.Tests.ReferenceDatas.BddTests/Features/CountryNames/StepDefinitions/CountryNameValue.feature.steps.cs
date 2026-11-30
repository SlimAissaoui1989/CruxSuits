using System.Net.Http.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.CountryNames.StepDefinitions;

public sealed partial class CountryNamesSteps
{
    [When(@"^the service requests the country name value for ""([^""]+)"" in ""([^""]+)""$")]
    public async Task WhenServiceRequestsNameValue(string id, string languageId)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync($"/api/v1/Countries/{id}/names/{languageId}/value");
    }

    [Then(@"^the country name value status is (\d+)$")]
    public void ThenNameValueStatusIs(int status) => Assert.Equal(status, (int)_response!.StatusCode);

    [Then(@"^the country name value is ""([^""]+)""$")]
    public async Task ThenNameValueIs(string expected) =>
        Assert.Equal(expected, await _response!.Content.ReadFromJsonAsync<string>());
}
