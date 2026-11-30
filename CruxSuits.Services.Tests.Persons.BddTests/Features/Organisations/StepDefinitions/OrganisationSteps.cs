using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Persons.Tests.BddTests;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

[Binding]
[Scope(Tag = "organisations")]
public sealed partial class OrganisationSteps
{
    private const string OrganisationsUrl = "/api/v1/Organisations";
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };
    private readonly Guid _unknownOrganisationId = Guid.NewGuid();
    private Guid _existingOrganisationId;
    private PersonsBddFixture _fixture = null!;
    private HttpClient _client = null!;
    private HttpResponseMessage? _response;

    [BeforeScenario("organisations")]
    public async Task StartApi()
    {
        _fixture = new PersonsBddFixture();
        await _fixture.InitializeAsync();
        _client = _fixture.Client;
    }

    [AfterScenario("organisations")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"an organisation named ""([^""]+)"" exists")]
    public async Task GivenOrganisationExists(string displayName)
    {
        using var response = await CreateOrganisationAsync(displayName, "Northwind");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        _existingOrganisationId = json.RootElement.GetProperty("Id").GetGuid();
    }

    [Given("no organisations exist")]
    public async Task GivenNoOrganisationsExist()
    {
        using var response = await _client.GetAsync(OrganisationsUrl);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    [Then("the organisation response status is (.*)")]
    public async Task ThenOrganisationResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private Task<HttpResponseMessage> CreateOrganisationAsync(string displayName, string alternateName) =>
        _client.PostAsJsonAsync(OrganisationsUrl, new
        {
            DisplayName = displayName,
            AlternateName = alternateName,
            OrganisationTypeId = 1
        }, ApiJsonOptions);

    private static string OrganisationUrl(Guid id) => $"{OrganisationsUrl}/{id}";
}
