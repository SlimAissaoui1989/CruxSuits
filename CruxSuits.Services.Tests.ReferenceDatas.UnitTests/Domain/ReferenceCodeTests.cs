using CruxSuits.Services.ReferenceDatas.Domain;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Domain;

public sealed class ReferenceCodeTests
{
    [Theory]
    [InlineData("SF", true)]
    [InlineData("ABC", true)]
    [InlineData("A", false)]
    [InlineData("ABCD", false)]
    [InlineData("ab", false)]
    public void Area_code_matches_request_rule(string code, bool expected) =>
        Assert.Equal(expected, AdministrativeAreaCodes.IsValid(code));

    [Theory]
    [InlineData("BRD", true)]
    [InlineData("ABCD", true)]
    [InlineData("AB", false)]
    [InlineData("ABCDE", false)]
    [InlineData("abc", false)]
    public void Locality_code_matches_request_rule(string code, bool expected) =>
        Assert.Equal(expected, LocalityCodes.IsValid(code));

    [Theory]
    [InlineData("TN-SF", "BRD", true)]
    [InlineData("TOOLONG-ID", "ABCD", false)]
    public void Locality_identifier_respects_existing_length(string parentId, string code, bool expected) =>
        Assert.Equal(expected, LocalityCodes.FitsIdentifier(parentId, code));

    [Theory]
    [InlineData('.', true)]
    [InlineData(',', true)]
    [InlineData('x', false)]
    public void Currency_separator_matches_request_rule(char separator, bool expected) =>
        Assert.Equal(expected, CurrencyFields.IsValidSeparator(separator));

    [Fact]
    public void Currency_text_fields_follow_request_lengths()
    {
        Assert.True(CurrencyFields.IsValidId("USD"));
        Assert.False(CurrencyFields.IsValidId("USDX"));
        Assert.True(CurrencyFields.IsValidNumericCode("840"));
        Assert.False(CurrencyFields.IsValidNumericCode("1234"));
        Assert.True(CurrencyFields.IsValidSymbol(null));
        Assert.False(CurrencyFields.IsValidSymbol(new string('x', 11)));
    }

    [Fact]
    public void Language_text_fields_follow_request_lengths()
    {
        Assert.True(LanguageFields.IsValidId("en"));
        Assert.False(LanguageFields.IsValidId("eng"));
        Assert.False(LanguageFields.IsValidName(""));
        Assert.True(LanguageFields.IsValidName(new string('x', 100)));
        Assert.False(LanguageFields.IsValidName(new string('x', 101)));
    }

    [Theory]
    [InlineData("en", true)]
    [InlineData("eng", false)]
    public void Language_create_request_matches_persistence_id_length(string id, bool expected)
    {
        var request = new LanguageRequest { Id = id, EnglishName = "English", NativeName = "English" };
        Assert.Equal(expected, Validator.TryValidateObject(request, new ValidationContext(request), null, true));
    }
}
