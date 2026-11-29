using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Tests;
using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

[Binding]
[Scope(Tag = "persons")]
public sealed partial class PersonSteps
{
    private const string PersonsUrl = "/api/v1/Persons";
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };
    private readonly Guid _unknownPersonId = Guid.NewGuid();
    private Guid _existingPersonId;
    private PersonsBddFixture _fixture = null!;
    private HttpClient _client = null!;
    private HttpResponseMessage? _response;

    [BeforeScenario("persons")]
    public async Task StartApi()
    {
        _fixture = new PersonsBddFixture();
        await _fixture.InitializeAsync();
        _client = _fixture.Client;
    }

    [AfterScenario("persons")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"a person named ""([^""]+) ([^""]+)"" exists")]
    public async Task GivenPersonExists(string firstName, string lastName)
    {
        using var response = await _client.PostAsJsonAsync(
            PersonsUrl, new { FirstName = firstName, LastName = lastName }, ApiJsonOptions);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        _existingPersonId = json.RootElement.GetProperty("Id").GetGuid();
    }

    [Then("the person response status is (.*)")]
    public async Task ThenPersonResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync();
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private static string PersonUrl(Guid id) => $"{PersonsUrl}/{id}";
}
