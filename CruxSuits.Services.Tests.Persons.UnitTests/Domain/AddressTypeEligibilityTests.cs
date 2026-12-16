using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class AddressTypeEligibilityTests
{
    [Theory]
    [InlineData(true, false, AddressOwnerKind.NaturalPerson, true)]
    [InlineData(true, false, AddressOwnerKind.Organisation, false)]
    [InlineData(false, true, AddressOwnerKind.NaturalPerson, false)]
    [InlineData(false, true, AddressOwnerKind.Organisation, true)]
    [InlineData(true, true, AddressOwnerKind.NaturalPerson, true)]
    [InlineData(true, true, AddressOwnerKind.Organisation, true)]
    [InlineData(false, false, AddressOwnerKind.NaturalPerson, false)]
    [InlineData(false, false, AddressOwnerKind.Organisation, false)]
    public void Allows_UsesOwnerKindAndConfiguredEligibility(
        bool naturalPerson, bool organisation, AddressOwnerKind ownerKind, bool expected)
    {
        var eligibility = new AddressTypeEligibility(naturalPerson, organisation);

        Assert.Equal(expected, eligibility.Allows(ownerKind));
    }
}
