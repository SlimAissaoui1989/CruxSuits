using System.Net;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    [When("the client deletes locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientDeletesLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}", TestAuthenticationMode.User);

    [Then("locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\" can no longer be retrieved")]
    public async Task ThenDeletedLocalityCannotBeRetrieved(string code, string countryId, string areaCode)
    {
        using var response = await _fixture.Client.GetAsync($"{LocalitiesUrl(countryId, areaCode)}/{code}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
