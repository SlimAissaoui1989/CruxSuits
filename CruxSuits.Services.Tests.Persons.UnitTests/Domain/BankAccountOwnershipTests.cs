using CruxSuits.Services.Persons.Domain;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Domain;

public sealed class BankAccountOwnershipTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void BelongsTo_ReturnsWhetherOwnerIdsMatch(bool sameOwner)
    {
        var ownerId = Guid.Parse("b0f8fc39-052c-4eca-911c-f42313ee5d81");
        var requestedOwnerId = sameOwner ? ownerId : Guid.Parse("c92e5455-07d5-41cf-b961-d6ad5221e4e6");

        Assert.Equal(sameOwner, BankAccountOwnership.BelongsTo(ownerId, requestedOwnerId));
    }
}
