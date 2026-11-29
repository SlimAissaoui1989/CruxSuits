using Reqnroll;
using System.Net.Http.Json;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [When(@"the client checks whether country ""([^""]*)"" exists")]
    public Task WhenClientChecksWhetherCountryExists(string id) =>
        SendAsync(HttpMethod.Get, $"/api/v1/Countries/{id}/exists");

    [Then("the country existence result is (true|false)")]
    public async Task ThenCountryExistenceResultIs(bool expected) =>
        Assert.Equal(expected, await _response!.Content.ReadFromJsonAsync<bool>());

    [Then("the country existence result is (.*)")]
    public async Task ThenResponseResultIs(bool expectedExists)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(bool.TryParse(body, out var actualExists),
            $"Expected a boolean response, but received '{body}'.");
        Assert.True(expectedExists == actualExists, body);
    }
}
