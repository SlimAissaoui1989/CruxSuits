namespace CruxSuits.Services.Persons.Domain;

public static class BankAccountOwnership
{
    public static bool BelongsTo(Guid accountOwnerId, Guid requestedOwnerId) => accountOwnerId == requestedOwnerId;
}
