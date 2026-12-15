using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    [When("the client lists localities in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientListsLocalities(string countryId, string areaCode) =>
        _response = await _fixture.Client.GetAsync(LocalitiesUrl(countryId, areaCode), TestAuthenticationMode.User);

    [When("the client requests locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientRequestsLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.GetAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}", TestAuthenticationMode.User);

    [Then("the locality response contains (.*) localities")]
    public async Task ThenLocalityResponseContains(int count)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var localities = JsonSerializer.Deserialize<List<LocalityResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(count, localities!.Count);
    }
}
