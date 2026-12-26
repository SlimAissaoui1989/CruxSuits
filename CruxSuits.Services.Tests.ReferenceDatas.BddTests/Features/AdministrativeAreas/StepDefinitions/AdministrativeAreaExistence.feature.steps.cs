using System.Text.Json;
using Reqnroll;
using System.Net.Http.Json;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

public sealed partial class AdministrativeAreaSteps
{
    [When(@"the client checks whether administrative area ""([^""]*)"" exists")]
    public async Task WhenClientChecksWhetherAdministrativeAreaExists(string id)
    {
        _response?.Dispose();
        _response = await _fixture.Client.GetAsync(
            $"/api/v1/AdministrativeAreas/{id}/exists",
            TestAuthenticationMode.Service);
    }

    [Then("^the administrative area existence result is (true|false)$")]
    public async Task ThenAdministrativeAreaExistenceResultIs(bool expected)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(bool.TryParse(responseBody, out var actual),
            $"Expected a boolean response, but received '{responseBody}'.");
        Assert.True(expected == actual, responseBody);
        Assert.Equal(expected, JsonSerializer.Deserialize<bool>(responseBody, JsonSerializerOptions.Web));
    }
}
