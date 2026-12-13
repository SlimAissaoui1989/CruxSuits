using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Localities.StepDefinitions;

public sealed partial class LocalitySteps
{
    private static readonly IReadOnlyDictionary<string, LocalityAutocompleteSeed[]> AutocompleteData =
        new Dictionary<string, LocalityAutocompleteSeed[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["sf"] =
            [
                new("TN-SF-SFX", "Sfax", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-ACH", "Achichina", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AGR", "Agareb", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AIN", "Aïn", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AMR", "Amra", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-BRL", "Bir Ali", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-CHH", "Chihia", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-GRB", "Gremda", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-GRM", "Gribaa", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-HDJ", "Hadjeb", "TN-SF", "SF", "Sfax Governorate")
            ],
            ["sfa"] =
            [
                new("TN-SF-SFX", "Sfax", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-ACH", "Achichina", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AGR", "Agareb", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AIN", "Aïn", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-AMR", "Amra", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-BRL", "Bir Ali", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-CHH", "Chihia", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-GRB", "Gremda", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-GRM", "Gribaa", "TN-SF", "SF", "Sfax Governorate"),
                new("TN-SF-HDJ", "Hadjeb", "TN-SF", "SF", "Sfax Governorate")
            ],
            ["tun"] =
            [
                new("TN-TU-TUN", "Tunis", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-BRD", "Le Bardo", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-CRT", "Carthage", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-GLT", "La Goulette", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-KRM", "Le Kram", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-MRS", "La Marsa", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-SDB", "Sidi Bou Saïd", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-TU-SDH", "Sidi Hassine", "TN-TU", "TU", "Tunis Governorate"),
                new("TN-AR-ARN", "Ariana", "TN-AR", "AR", "Ariana Governorate"),
                new("TN-AR-ETT", "Ettadhamen", "TN-AR", "AR", "Ariana Governorate")
            ],
            ["gabes"] =
            [
                new("TN-GA-BCH", "Bechri", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-CHN", "Chenini", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-DKH", "Dkhilet Toujane", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-GBS", "Gabès", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-GHN", "Ghannouch", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-HBB", "Hamma", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-HMM", "Mareth", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-KTT", "Kettana", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-MET", "Metouia", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-GA-MNZ", "Menzel Habib", "TN-GA", "GA", "Gabes Governorate")
            ],
            ["tou"] =
            [
                new("TN-GA-DKH", "Dkhilet Toujane", "TN-GA", "GA", "Gabes Governorate"),
                new("TN-KF-TRF", "Touiref", "TN-KF", "KF", "Kef Governorate"),
                new("TN-MS-AMI", "Amiret Touazra", "TN-MS", "MS", "Monastir Governorate"),
                new("TN-MS-TOU", "Touza", "TN-MS", "MS", "Monastir Governorate")
            ],
            ["ka"] =
            [
                new("TN-AR-KLT", "Kalâat El Andalous", "TN-AR", "AR", "Ariana Governorate"),
                new("TN-JE-KLM", "Kalaa - Maaden - Farksan", "TN-JE", "JE", "Jendouba Governorate"),
                new("TN-KF-KAL", "Kalâat Khasba", "TN-KF", "KF", "Kef Governorate"),
                new("TN-KF-KLT", "Kalaat Senan", "TN-KF", "KF", "Kef Governorate"),
                new("TN-KR-KRN", "Kairouan", "TN-KR", "KR", "Kairouan Governorate"),
                new("TN-KS-KSS", "Kasserine", "TN-KS", "KS", "Kasserine Governorate"),
                new("TN-MS-MNZ", "Menzel Kamel", "TN-MS", "MS", "Monastir Governorate"),
                new("TN-SS-KLK", "Kalâa Kebira", "TN-SS", "SS", "Sousse Governorate"),
                new("TN-SS-KLS", "Kalâa Seghira", "TN-SS", "SS", "Sousse Governorate"),
                new("TN-KR-ABD", "Abida", "TN-KR", "KR", "Kairouan Governorate")
            ]
        };

    [Given(@"the autocomplete test data for ""([^""]*)"" exists")]
    public async Task GivenAutocompleteTestDataExists(string query)
    {
        if (!AutocompleteData.TryGetValue(query, out var localities))
            throw new ArgumentOutOfRangeException(nameof(query), query, "No autocomplete fixture data is defined for this query.");

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var cancellationToken = TestContext.Current.CancellationToken;
        var areaIds = localities.Select(locality => locality.AdministrativeAreaId).Distinct().ToArray();
        var existingAreaIds = await context.AdministrativeAreas
            .Where(area => areaIds.Contains(area.Id))
            .Select(area => area.Id)
            .ToListAsync(cancellationToken);
        var missingAreas = localities
            .Where(locality => !existingAreaIds.Contains(locality.AdministrativeAreaId))
            .DistinctBy(locality => locality.AdministrativeAreaId)
            .Select(locality => new AdministrativeArea
            {
                Id = locality.AdministrativeAreaId,
                CountryId = "TN",
                Code = locality.AreaCode
            })
            .ToArray();
        context.AdministrativeAreas.AddRange(missingAreas);

        var existingAreaNameIds = await context.AdministrativeAreaNames
            .Where(name => areaIds.Contains(name.AdministrativeAreaId) && name.LanguageId == "en")
            .Select(name => name.AdministrativeAreaId)
            .ToListAsync(cancellationToken);
        context.AdministrativeAreaNames.AddRange(localities
            .Where(locality => !existingAreaNameIds.Contains(locality.AdministrativeAreaId))
            .DistinctBy(locality => locality.AdministrativeAreaId)
            .Select(locality => new AdministrativeAreaName
            {
                AdministrativeAreaId = locality.AdministrativeAreaId,
                LanguageId = "en",
                Name = locality.AreaName
            }));

        var localityIds = localities.Select(locality => locality.Id).ToArray();
        var existingLocalityIds = await context.Localities
            .Where(locality => localityIds.Contains(locality.Id))
            .Select(locality => locality.Id)
            .ToListAsync(cancellationToken);
        context.Localities.AddRange(localities
            .Where(locality => !existingLocalityIds.Contains(locality.Id))
            .Select(locality => new Locality
            {
                Id = locality.Id,
                AdministrativeAreaId = locality.AdministrativeAreaId,
                Code = locality.Code
            }));

        var existingLocalityNameIds = await context.LocalityNames
            .Where(name => localityIds.Contains(name.LocalityId) && name.LanguageId == "en")
            .Select(name => name.LocalityId)
            .ToListAsync(cancellationToken);
        context.LocalityNames.AddRange(localities
            .Where(locality => !existingLocalityNameIds.Contains(locality.Id))
            .Select(locality => new LocalityName
            {
                LocalityId = locality.Id,
                LanguageId = "en",
                Name = locality.Name
            }));

        await context.SaveChangesAsync(cancellationToken);
    }

    [Then("the locality suggestions are ranked in this order: \"([^\"]*)\"")]
    public async Task ThenSuggestionsAreRankedInOrder(string ids)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var suggestions = JsonSerializer.Deserialize<List<LocalitySuggestionResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(suggestions);
        var expectedIds = ids.Split(',', StringSplitOptions.TrimEntries);
        Assert.Equal(expectedIds, suggestions.Select(suggestion => suggestion.LocalityId));
    }

    [Then("the locality suggestion response contains (.*) localities")]
    public async Task ThenLocalitySuggestionResponseContains(int count)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var suggestions = JsonSerializer.Deserialize<List<LocalitySuggestionResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(count, suggestions!.Count);
    }

    [Then("the first locality suggestion is \"([^\"]*)\" with label \"([^\"]*)\"")]
    public async Task ThenFirstLocalitySuggestionMatches(string id, string label)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var suggestions = JsonSerializer.Deserialize<List<LocalitySuggestionResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(suggestions);
        Assert.NotEmpty(suggestions);
        Assert.Equal((id, label), (suggestions[0].LocalityId, suggestions[0].DisplayLabel));
    }

    [When("the client searches localities for \"([^\"]*)\" in language \"([^\"]*)\"")]
    public async Task WhenClientSearchesLocalities(string query, string languageId)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"/api/v1/Localities/Autocomplete?q={Uri.EscapeDataString(query)}");
        request.Headers.AcceptLanguage.ParseAdd(languageId);
        _response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);
    }

    [Then("the locality suggestions contain \"([^\"]*)\" named \"([^\"]*)\" in area \"([^\"]*)\" and country \"([^\"]*)\"")]
    public async Task ThenSuggestionsContainLocality(string id, string name, string areaId, string countryId)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var suggestions = JsonSerializer.Deserialize<List<LocalitySuggestionResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(suggestions);
        var suggestion = Assert.Single(suggestions, item => item.Id == id);
        Assert.Equal((name, areaId, countryId), (suggestion.Name, suggestion.AdministrativeAreaId, suggestion.CountryId));
    }

    private sealed record LocalityAutocompleteSeed(
        string Id,
        string Name,
        string AdministrativeAreaId,
        string AreaCode,
        string AreaName)
    {
        public string Code => Id[(AdministrativeAreaId.Length + 1)..];
    }
}
