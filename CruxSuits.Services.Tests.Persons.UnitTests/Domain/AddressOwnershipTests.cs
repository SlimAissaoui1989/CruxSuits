using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class AddressOwnershipTests
{
    [Fact]
    public void BelongsTo_AcceptsTheSameOwner()
    {
        var ownerId = Guid.NewGuid();

        Assert.True(AddressOwnership.BelongsTo(ownerId, ownerId));
    }

    [Fact]
    public void BelongsTo_RejectsAnotherOwner()
    {
        Assert.False(AddressOwnership.BelongsTo(Guid.NewGuid(), Guid.NewGuid()));
    }
}
