using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Services.Persons.Tests.BddTests;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

[Binding]
[Scope(Tag = "organisations")]
public sealed partial class OrganisationSteps
{
    private const string OrganisationsUrl = "/api/v1/Organisations";
    private readonly Guid _unknownOrganisationId = Guid.NewGuid();
    private Guid _existingOrganisationId;
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpClient Client => _fixture.Client;
    private HttpResponseMessage? _response;

    [BeforeScenario("organisations")]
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

    [AfterScenario("organisations")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"an organisation named ""([^""]+)"" exists")]
    public async Task GivenOrganisationExists(string displayName)
    {
        using var response = await CreateOrganisationAsync(displayName, "Northwind");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var organisation = await response.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        _existingOrganisationId = organisation.Id;
    }

    [Given("no organisations exist")]
    public async Task GivenNoOrganisationsExist()
    {
        using var response = await Client.GetAsync(OrganisationsUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organisations = await response.Content.ReadFromJsonAsync<OrganisationResponse[]>(TestContext.Current.CancellationToken);
        Assert.Empty(organisations!);
    }

    [Then("the organisation response status is (.*)")]
    public async Task ThenOrganisationResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private Task<HttpResponseMessage> CreateOrganisationAsync(string displayName, string alternateName) =>
        Client.PostAsync(OrganisationsUrl,
            new OrganisationRequest
            {
                DisplayName = displayName,
                AlternateName = alternateName,
                OrganisationTypeId = 1
            },
            TestAuthenticationMode.User);

    private static string OrganisationUrl(Guid id) => $"{OrganisationsUrl}/{id}";
}
