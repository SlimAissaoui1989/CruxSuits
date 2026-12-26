using CruxSuits.Tests.Shared;
using Reqnroll;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.AdministrativeAreas.StepDefinitions;

public sealed partial class AdministrativeAreaSteps
{
    [When("the client creates administrative area \"([^\"]*)\" in country \"([^\"]*)\"")]
    public async Task WhenClientCreatesArea(string code, string countryId) =>
        _response = await _fixture.Client.PostAsync(AreasUrl(countryId), new { Code = code }, TestAuthenticationMode.User);
}

