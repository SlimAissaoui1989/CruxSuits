namespace CruxSuits.Services.Persons.Domain;

public readonly record struct BankAccountTypeEligibility(bool AllowsNaturalPerson, bool AllowsOrganisation)
{
    public bool AllowsAnyOwner => AllowsNaturalPerson || AllowsOrganisation;
}
