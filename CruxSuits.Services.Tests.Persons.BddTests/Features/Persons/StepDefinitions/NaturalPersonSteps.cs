using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Services.Persons.Tests.BddTests;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

[Binding]
[Scope(Tag = "persons")]
public sealed partial class NaturalPersonSteps
{
    private const string PersonsUrl = "/api/v1/NaturalPersons";
    private readonly Guid _unknownNaturalPersonId = Guid.NewGuid();
    private Guid _existingNaturalPersonId;
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpClient Client => _fixture.Client;
    private HttpResponseMessage? _response;

    [BeforeScenario("persons")]
    public async Task StartApi(ScenarioContext scenarioContext)
    {
        _ownsFixture = !scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture();
            await _fixture.InitializeAsync(TestContext.Current.CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
    }

    [AfterScenario("persons")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"a person named ""([^""]+) ([^""]+)"" exists")]
    public async Task GivenPersonExists(string firstName, string lastName)
    {
        using var response = await Client.PostAsync(
            PersonsUrl,
            new NaturalPersonRequest { FirstName = firstName, LastName = lastName },
            TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var person = await response.Content.ReadFromJsonAsync<NaturalPersonResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(person);
        _existingNaturalPersonId = person.Id;
    }

    [Then("the person response status is (.*)")]
    public async Task ThenNaturalPersonResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private static string NaturalPersonUrl(Guid id) => $"{PersonsUrl}/{id}";
}
