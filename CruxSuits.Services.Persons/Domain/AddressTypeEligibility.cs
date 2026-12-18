namespace CruxSuits.Services.Persons.Domain;

public enum AddressOwnerKind
{
    NaturalPerson,
    Organisation
}

public readonly record struct AddressTypeEligibility(
    bool AllowsNaturalPerson,
    bool AllowsOrganisation)
{
    public bool AllowsAnyOwner => AllowsNaturalPerson || AllowsOrganisation;

    public bool Allows(AddressOwnerKind ownerKind) => ownerKind switch
    {
        AddressOwnerKind.NaturalPerson => AllowsNaturalPerson,
        AddressOwnerKind.Organisation => AllowsOrganisation,
        _ => false
    };
}
