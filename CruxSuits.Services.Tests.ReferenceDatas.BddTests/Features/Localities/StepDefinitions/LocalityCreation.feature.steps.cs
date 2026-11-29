using System.Net.Http.Json;
using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    [When("the client creates locality \"([^\"]*)\" in country \"([^\"]*)\" and area \"([^\"]*)\"")]
    public async Task WhenClientCreatesLocality(string code, string countryId, string areaCode) =>
        _response = await _fixture.Client.PostAsJsonAsync(LocalitiesUrl(countryId, areaCode), new { Code = code }, ApiJsonOptions);

    [Then("the locality response identifies \"([^\"]*)\" with code \"([^\"]*)\"")]
    public async Task ThenLocalityResponseIdentifies(string id, string code)
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(id, json.RootElement.GetProperty("Id").GetString());
        Assert.Equal(code, json.RootElement.GetProperty("Code").GetString());
    }
}
