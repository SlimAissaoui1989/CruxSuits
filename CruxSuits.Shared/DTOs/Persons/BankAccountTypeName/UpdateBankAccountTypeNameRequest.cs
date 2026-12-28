using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

public sealed record UpdateBankAccountTypeNameRequest
{
    [Required]
    [MaxLength(250)]
    public string Name { get; init; } = null!;
}
