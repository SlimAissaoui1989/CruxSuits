using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    [When("the client lists localities in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientListsLocalities(string countryId, string areaCode) =>
        _response = await _fixture.Client.GetAsync(LocalitiesUrl(countryId, areaCode));

    [When("the client requests locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientRequestsLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.GetAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}");

    [Then("the locality response contains (.*) localities")]
    public async Task ThenLocalityResponseContains(int count)
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(count, json.RootElement.GetArrayLength());
    }
}
