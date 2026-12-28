namespace CruxSuits.Services.Persons.Domain;

public readonly record struct BankAccountTypeEligibility(bool AllowsNaturalPerson, bool AllowsOrganisation)
{
    public bool AllowsAnyOwner => AllowsNaturalPerson || AllowsOrganisation;

    public bool Allows(BankAccountOwnerKind ownerKind) => ownerKind switch
    {
        BankAccountOwnerKind.NaturalPerson => AllowsNaturalPerson,
        BankAccountOwnerKind.Organisation => AllowsOrganisation,
        _ => false
    };
}

public enum BankAccountOwnerKind
{
    NaturalPerson,
    Organisation
}
