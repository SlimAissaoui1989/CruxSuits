namespace CruxSuits.Shared.DTOs.Persons.BankAccount;

public sealed record BankAccountResponse
{
    public int Id { get; init; }

    public string Iban { get; init; } = null!;

    public string BankName { get; init; } = null!;

    public int CountryId { get; init; }

    public int? BankAccountTypeId { get; init; }

    public ICollection<Guid>? Files { get; init; }
}
