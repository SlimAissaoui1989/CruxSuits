using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.BankAccount;

public record BankAccountRequest
{
    [Required, MaxLength(20)]
    public string Iban { get; init; } = null!;

    [Required, MaxLength(50)]
    public string BankName { get; init; } = null!;

    public int CountryId { get; init; }

    [Range(1, int.MaxValue)]
    public int BankAccountTypeId { get; init; }
}
