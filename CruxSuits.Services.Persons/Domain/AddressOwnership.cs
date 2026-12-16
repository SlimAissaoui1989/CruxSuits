namespace CruxSuits.Services.Persons.Domain;

public static class AddressOwnership
{
    public static bool BelongsTo(Guid addressOwnerId, Guid requestedOwnerId) =>
        addressOwnerId == requestedOwnerId;
}
