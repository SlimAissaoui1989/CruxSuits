using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Shared.Constants;
using Reqnroll;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

[Binding]
public sealed partial class CountriesControllerSteps
{
    private ReferenceDatasBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private string? _deletedCountryId;

    [BeforeScenario("countries")]
    public async Task StartApi(ScenarioContext scenarioContext)
    {
        _ownsFixture = !scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new ReferenceDatasBddFixture();
            await _fixture.InitializeAsync();
        }
        else
            _fixture = await ReferenceDatasBddFixture.GetSharedAsync();
    }

    [AfterScenario("countries")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    private async Task SendAsync(
        HttpMethod method,
        string uri,
        object? body = null,
        string? acceptLanguage = null,
        CruxSuits.Tests.Shared.TestAuthenticationMode authenticationMode = TestAuthenticationMode.User)
    {
        _response?.Dispose();
        using var request = new HttpRequestMessage(method, uri);
        if (body is not null)
            request.Content = JsonContent.Create(body, options: new JsonSerializerOptions { PropertyNamingPolicy = null });
        if (!string.IsNullOrWhiteSpace(acceptLanguage))
            request.Headers.TryAddWithoutValidation(HttpHeaderNames.AcceptLanguage, acceptLanguage);
        _response = await _fixture.Client.SendAsync(request, authenticationMode);
    }

}
