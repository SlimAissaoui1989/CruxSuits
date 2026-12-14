using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

[assembly: AssemblyFixture(typeof(ReferenceDataServiceIntegrationFixture))]
namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;

public sealed class ReferenceDataServiceIntegrationFixture : TestApiFixture<ReferenceDataContext>, IAsyncLifetime
{
    public ReferenceDataServiceIntegrationFixture()
        : base("ReferenceDatas", "integration", databaseProvider: null, localConnectionString: null, factory: new ReferenceDatasApiFactory())
    {
    }

    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        EnvironmentVariables["Localization__DefaultLanguageId"] = "en";
        return Task.CompletedTask;
    }

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();

        context.AddRange(
            new Language { Id = "ar", EnglishName = "Arabic", NativeName = "العربية", IsRightToLeft = true },
            new Language { Id = "fr", EnglishName = "French", NativeName = "Français" },
            new Language { Id = "en", EnglishName = "English", NativeName = "English" },
            new Currency { Id = "USD", NumericCode = "840", Symbol = "$", MinorUnit = 2 },
            new Currency { Id = "TND", NumericCode = "788", Symbol = "د.ت", MinorUnit = 3 },
            new Currency { Id = "QXZ", NumericCode = "993" },
            new Country { Id = "US", Alpha3Code = "USA", NumericCode = "840", PhoneCode = "+1", CurrencyId = "USD" },
            new Country { Id = "TN", Alpha3Code = "TUN", NumericCode = "788", PhoneCode = "+216", CurrencyId = "TND" },
            new Country { Id = "QJ", Alpha3Code = "QJZ", NumericCode = "995", CurrencyId = "USD" },
            new AdministrativeArea { Id = "TN-TU", CountryId = "TN", Code = "TU" },
            new AdministrativeArea { Id = "TN-SF", CountryId = "TN", Code = "SF" },
            new Locality { Id = "TN-TU-BRD", AdministrativeAreaId = "TN-TU", Code = "BRD" },
            new Locality { Id = "TN-SF-SFX", AdministrativeAreaId = "TN-SF", Code = "SFX" },
            new CountryName { CountryId = "US", LanguageId = "en", Name = "United States", Nationality = "American" },
            new CountryName { CountryId = "US", LanguageId = "fr", Name = "États-Unis", Nationality = "Américain" },
            new CountryName { CountryId = "US", LanguageId = "ar", Name = "الولايات المتحدة", Nationality = "أمريكي" },
            new CountryName { CountryId = "TN", LanguageId = "en", Name = "Tunisia", Nationality = "Tunisian" },
            new CountryName { CountryId = "TN", LanguageId = "fr", Name = "Tunisie", Nationality = "Tunisien" },
            new CountryName { CountryId = "TN", LanguageId = "ar", Name = "تونس", Nationality = "تونسي" },
            new CurrencyName { CurrencyId = "USD", LanguageId = "en", Name = "US Dollar" },
            new CurrencyName { CurrencyId = "USD", LanguageId = "fr", Name = "dollar des États-Unis" },
            new CurrencyName { CurrencyId = "USD", LanguageId = "ar", Name = "دولار أمريكي" },
            new CurrencyName { CurrencyId = "TND", LanguageId = "en", Name = "Tunisian Dinar" },
            new CurrencyName { CurrencyId = "TND", LanguageId = "fr", Name = "dinar tunisien" },
            new CurrencyName { CurrencyId = "TND", LanguageId = "ar", Name = "دينار تونسي" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-TU", LanguageId = "en", Name = "Tunis Governorate" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-TU", LanguageId = "fr", Name = "Gouvernorat de Tunis" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-TU", LanguageId = "ar", Name = "ولاية تونس" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-SF", LanguageId = "en", Name = "Sfax Governorate" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-SF", LanguageId = "fr", Name = "Gouvernorat de Sfax" },
            new AdministrativeAreaName { AdministrativeAreaId = "TN-SF", LanguageId = "ar", Name = "ولاية صفاقس" },
            new LocalityName { LocalityId = "TN-TU-BRD", LanguageId = "en", Name = "Le Bardo" },
            new LocalityName { LocalityId = "TN-SF-SFX", LanguageId = "en", Name = "Sfax" },
            new LocalityName { LocalityId = "TN-TU-BRD", LanguageId = "fr", Name = "Le Bardo" },
            new LocalityName { LocalityId = "TN-TU-BRD", LanguageId = "ar", Name = "باردو" });
        await context.SaveChangesAsync(cancellationToken);
    }
}
