using System.Text.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

public sealed partial class AdministrativeAreaSteps
{
    [When("the client lists administrative areas in country \"([^\"]*)\"")]
    public async Task WhenClientListsAreas(string countryId) =>
        _response = await _fixture.Client.GetAsync(AreasUrl(countryId), TestAuthenticationMode.User);

    [When("the client requests administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientRequestsArea(string code, string countryId) =>
        _response = await _fixture.Client.GetAsync($"{AreasUrl(countryId)}/{code}", TestAuthenticationMode.User);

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
}

