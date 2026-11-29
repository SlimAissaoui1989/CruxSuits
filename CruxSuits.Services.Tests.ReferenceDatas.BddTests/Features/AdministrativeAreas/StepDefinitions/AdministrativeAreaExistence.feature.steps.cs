using Reqnroll;
using System.Net.Http.Json;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

public sealed partial class AdministrativeAreaSteps
{
    [When(@"the client checks whether administrative area ""([^""]*)"" exists")]
    public async Task WhenClientChecksWhetherAdministrativeAreaExists(string id)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync($"/api/v1/AdministrativeAreas/{id}/exists");
    }

    [Then("the administrative area existence result is (true|false)")]
    public async Task ThenAdministrativeAreaExistenceResultIs(bool expected) =>
        Assert.Equal(expected, await _response!.Content.ReadFromJsonAsync<bool>());
}
