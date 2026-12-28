using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

public sealed record BankAccountTypeNameRequest
{
    [Required]
    [MaxLength(2)]
    public string LanguageId { get; init; } = null!;

    [Required]
    [MaxLength(250)]
    public string Name { get; init; } = null!;
}
