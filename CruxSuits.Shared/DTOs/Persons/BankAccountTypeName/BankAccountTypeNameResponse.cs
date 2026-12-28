namespace CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

public sealed record BankAccountTypeNameResponse
{
    public int BankAccountTypeId { get; init; }

    public string LanguageId { get; init; } = null!;

    public string Name { get; init; } = null!;
}
