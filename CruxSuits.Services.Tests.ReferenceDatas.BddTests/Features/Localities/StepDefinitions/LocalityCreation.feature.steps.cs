using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{

    [When("the client creates locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientCreatesLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.PostAsync(LocalitiesUrl(countryId, areaCode), new { Code = code }, TestAuthenticationMode.User);

    [Then("the locality response identifies \"([^\"]*)\" with code \"([^\"]*)\"")]
    public async Task ThenLocalityResponseIdentifies(string id, string code)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var locality = JsonSerializer.Deserialize<LocalityResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(id, locality!.Id);
        Assert.Equal(code, locality.Code);
    }
}
