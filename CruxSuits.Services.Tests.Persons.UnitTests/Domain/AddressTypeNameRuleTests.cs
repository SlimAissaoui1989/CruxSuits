using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class AddressTypeNameRuleTests
{
    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData("Domicile", true)]
    [InlineData("المنزل", true)]
    public void IsAllowed_ValidatesName(string? name, bool expected)
    {
        Assert.Equal(expected, AddressTypeNameRule.IsAllowed(name));
    }

    [Theory]
    [InlineData(250, true)]
    [InlineData(251, false)]
    public void IsAllowed_ValidatesMaximumLength(int length, bool expected)
    {
        Assert.Equal(expected, AddressTypeNameRule.IsAllowed(new string('a', length)));
    }
}
