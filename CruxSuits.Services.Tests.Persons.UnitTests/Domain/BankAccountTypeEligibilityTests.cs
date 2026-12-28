using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class BankAccountTypeEligibilityTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void AllowsAnyOwner_ReturnsWhetherAtLeastOneOwnerIsAllowed(bool naturalPerson, bool organisation, bool expected)
    {
        var eligibility = new BankAccountTypeEligibility(naturalPerson, organisation);

        Assert.Equal(expected, eligibility.AllowsAnyOwner);
    }
}
