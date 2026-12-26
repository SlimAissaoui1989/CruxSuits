namespace CruxSuits.Shared.DTOs.Persons.AddressTypeName;

public sealed record AddressTypeNameResponse
{
    public int AddressTypeId { get; init; }

    public string LanguageId { get; init; } = null!;

    public string Name { get; init; } = null!;
}
