using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class BankAccountTypeNameRuleTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData(" \t\n", false)]
    [InlineData("Compte courant", true)]
    [InlineData("حساب شخصي", true)]
    public void IsValid_ReturnsWhetherNameIsValid(string? name, bool expected)
    {
        Assert.Equal(expected, BankAccountTypeNameRule.IsValid(name));
    }

    [Fact]
    public void IsValid_UsesUtf16LengthForTheLimit()
    {
        var atLimit = string.Concat(Enumerable.Repeat("😀", 125));

        Assert.True(BankAccountTypeNameRule.IsValid(atLimit));
        Assert.False(BankAccountTypeNameRule.IsValid(atLimit + "a"));
    }
}
