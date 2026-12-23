using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Profiles;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Services;

public sealed class CatalogUpdateMappingTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(config =>
    {
        config.AddProfile<CurrencyProfile>();
        config.AddProfile<LanguageProfile>();
        config.AddProfile<CountryNameProfile>();
    }, NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void Currency_field_update_preserves_identity_and_translations()
    {
        var name = new CurrencyName { Id = 1, CurrencyId = "USD", LanguageId = "en", Name = "Dollar" };
        var currency = new Currency
        {
            Id = "USD", NumericCode = "840", DecimalSeparator = ',',
            Names = new List<CurrencyName> { name }
        };
        var request = new UpdateCurrencyRequest { NumericCode = "841", DecimalSeparator = '.' };

        Mapper.Map(request, currency);

        Assert.Equal("USD", currency.Id);
        Assert.Equal("841", currency.NumericCode);
        Assert.Same(name, Assert.Single(currency.Names));
    }

    [Fact]
    public void Language_field_update_preserves_identity()
    {
        var language = new Language { Id = "en", EnglishName = "Before", NativeName = "Before" };
        var request = new UpdateLanguageRequest { EnglishName = "After", NativeName = "After" };

        Mapper.Map(request, language);

        Assert.Equal("en", language.Id);
        Assert.Equal("After", language.EnglishName);
        Assert.False(language.IsRightToLeft);
    }

    [Fact]
    public void Country_name_mapping_includes_country_id_and_native_language_name()
    {
        var countryName = new CountryName
        {
            CountryId = "TN",
            Name = "Tunisie",
            Nationality = "Tunisienne",
            Language = new Language { Id = "fr", EnglishName = "French", NativeName = "Français" }
        };

        var response = Mapper.Map<CountryNameResponse>(countryName);

        Assert.Equal("TN", response.CountryId);
        Assert.Equal("Français", response.LanguageName);
    }
}
