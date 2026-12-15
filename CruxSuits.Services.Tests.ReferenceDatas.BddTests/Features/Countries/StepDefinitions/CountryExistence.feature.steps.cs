using System.Text.Json;
using Reqnroll;
using System.Net.Http.Json;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [When(@"the client checks whether country ""([^""]*)"" exists")]
    public async Task WhenClientChecksWhetherCountryExists(string id)
    {
        _response = await _fixture.Client.GetAsync(
            $"/api/v1/Countries/{id}/exists",
            authenticationMode: TestAuthenticationMode.Service);
    }

    [Then("the country existence result is (true|false)")]
    public async Task ThenCountryExistenceResultIs(bool expected)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(expected, JsonSerializer.Deserialize<bool>(responseBody, JsonSerializerOptions.Web));
    }

    [Then("the country existence result is (.*)")]
    public async Task ThenResponseResultIs(bool expectedExists)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(bool.TryParse(body, out var actualExists),
            $"Expected a boolean response, but received '{body}'.");
        Assert.True(expectedExists == actualExists, body);
    }
}
