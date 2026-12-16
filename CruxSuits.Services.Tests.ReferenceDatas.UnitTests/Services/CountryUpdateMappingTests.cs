using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Profiles;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Services;

public sealed class CountryUpdateMappingTests
{
    private static readonly IMapper Mapper = new MapperConfiguration(
        config => config.AddProfile<CountryProfile>(), NullLoggerFactory.Instance).CreateMapper();

    [Fact]
    public void Country_field_update_preserves_identity_and_translations()
    {
        var translation = new CountryName { Id = 7, CountryId = "TN", LanguageId = "en", Name = "Tunisia" };
        var country = new Country
        {
            Id = "TN", Alpha3Code = "OLD", NumericCode = "111", CurrencyId = "TND",
            Names = new List<CountryName> { translation }
        };
        var request = new UpdateCountryRequest
        {
            Alpha3Code = "TUN", NumericCode = "788", CurrencyId = "TND"
        };

        Mapper.Map(request, country);

        Assert.Equal("TN", country.Id);
        Assert.Equal("TUN", country.Alpha3Code);
        Assert.Equal("788", country.NumericCode);
        Assert.Same(translation, Assert.Single(country.Names));
    }
}
