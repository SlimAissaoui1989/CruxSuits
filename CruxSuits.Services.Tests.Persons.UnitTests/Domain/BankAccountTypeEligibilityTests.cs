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

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void Allows_ReturnsAvailabilityForEachOwner(bool naturalPerson, bool organisation)
    {
        var eligibility = new BankAccountTypeEligibility(naturalPerson, organisation);

        Assert.Equal(naturalPerson, eligibility.Allows(BankAccountOwnerKind.NaturalPerson));
        Assert.Equal(organisation, eligibility.Allows(BankAccountOwnerKind.Organisation));
        Assert.False(eligibility.Allows((BankAccountOwnerKind)int.MaxValue));
    }
}
