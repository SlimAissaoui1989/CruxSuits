using CruxSuits.Services.ReferenceDatas.Domain;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Domain;

public sealed class CountryCodesTests
{
    [Theory]
    [InlineData("TN", true)]
    [InlineData("T", false)]
    [InlineData("T1", false)]
    [InlineData("éN", false)]
    public void Country_id_uses_two_ascii_letters(string code, bool expected) =>
        Assert.Equal(expected, CountryCodes.IsValidId(code));

    [Theory]
    [InlineData("TUN", true)]
    [InlineData("TU", false)]
    [InlineData("TU1", false)]
    public void Alpha3_uses_three_ascii_letters(string code, bool expected) =>
        Assert.Equal(expected, CountryCodes.IsValidAlpha3(code));

    [Theory]
    [InlineData("788", true)]
    [InlineData("78", false)]
    [InlineData("78A", false)]
    [InlineData("٧٨٨", false)]
    public void Numeric_code_uses_three_ascii_digits(string code, bool expected) =>
        Assert.Equal(expected, CountryCodes.IsValidNumeric(code));
}
