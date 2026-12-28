namespace CruxSuits.Shared.DTOs.Persons.BankAccountType;

public record BankAccountTypeRequest
{
    public bool IsNaturalPersonBankAccountType { get; init; }
    public bool IsOrganisationBankAccountType { get; init; }
}
