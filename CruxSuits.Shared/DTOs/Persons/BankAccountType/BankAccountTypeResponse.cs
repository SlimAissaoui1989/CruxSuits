namespace CruxSuits.Shared.DTOs.Persons.BankAccountType;

public sealed record BankAccountTypeResponse
{
    public int Id { get; init; }

    public string? Name { get; init; }

    public bool IsNaturalPersonBankAccountType { get; init; }

    public bool IsOrganisationBankAccountType { get; init; }
}
