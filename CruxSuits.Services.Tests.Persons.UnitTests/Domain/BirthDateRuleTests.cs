using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class BirthDateRuleTests
{
    private static readonly DateOnly Today = new(2026, 12, 16);

    [Fact]
    public void MissingBirthDateIsAllowed() => Assert.True(BirthDateRule.IsAllowed(null, Today));

    [Theory]
    [InlineData(2026, 12, 15, true)]
    [InlineData(2026, 12, 16, false)]
    [InlineData(2026, 12, 17, false)]
    public void BirthDateMustPrecedeToday(int year, int month, int day, bool expected) =>
        Assert.Equal(expected, BirthDateRule.IsAllowed(new DateOnly(year, month, day), Today));
}
