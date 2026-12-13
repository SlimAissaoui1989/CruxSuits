using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.LocalityNames.StepDefinitions;

public sealed partial class LocalityNamesSteps
{
    [When(@"^the service requests the locality name value for ""([^""]+)"" in ""([^""]+)""$")]
    public async Task WhenServiceRequestsNameValue(string id, string languageId)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync(
            $"/api/v1/Localities/{id}/names/{languageId}/value",
            TestAuthenticationMode.Service);
    }

    [Then(@"^the locality name value status is (\d+)$")]
    public void ThenNameValueStatusIs(int status) => Assert.Equal(status, (int)_response!.StatusCode);

    [Then(@"^the locality name value is ""([^""]+)""$")]
    public async Task ThenNameValueIs(string expected)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(expected, JsonSerializer.Deserialize<string>(responseBody, JsonSerializerOptions.Web));
    }
}
