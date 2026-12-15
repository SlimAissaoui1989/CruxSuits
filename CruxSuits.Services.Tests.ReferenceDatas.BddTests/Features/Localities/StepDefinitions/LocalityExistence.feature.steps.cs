using System.Text.Json;
using Reqnroll;
using System.Net.Http.Json;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    [When(@"the client checks whether locality ""([^""]*)"" exists")]
    public async Task WhenClientChecksWhetherLocalityExists(string id)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync(
            $"/api/v1/Localities/{id}/exists",
            TestAuthenticationMode.Service);
    }

    [Then("the locality existence result is (true|false)")]
    public async Task ThenLocalityExistenceResultIs(bool expected)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.Equal(expected, JsonSerializer.Deserialize<bool>(responseBody, JsonSerializerOptions.Web));
    }

    [Then("the locality existence result is (.*)")]
    public async Task ThenResponseResultIs(bool expectedExists)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(bool.TryParse(body, out var actualExists),
            $"Expected a boolean response, but received '{body}'.");
        Assert.True(expectedExists == actualExists, body);
    }

}
