using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.CurrencyNames.StepDefinitions;

[Binding]
[Scope(Tag = "currencyNames")]
public sealed partial class CurrencyNamesSteps
{
    private ReferenceDatasBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private readonly List<ExpectedCurrencyName> _expectedNames = [];

    [BeforeScenario("currencyNames")]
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

    [AfterScenario("currencyNames")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given("the supported languages are \"(.*)\", \"(.*)\" and \"(.*)\"")]
    public async Task GivenSupportedLanguages(string firstLanguageId, string secondLanguageId, string thirdLanguageId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var supportedLanguageIds = await context.Languages.Select(language => language.Id).ToListAsync();

        Assert.Contains(firstLanguageId, supportedLanguageIds);
        Assert.Contains(secondLanguageId, supportedLanguageIds);
        Assert.Contains(thirdLanguageId, supportedLanguageIds);
    }

    private sealed record ExpectedCurrencyName(string LanguageId, string Name);
}
