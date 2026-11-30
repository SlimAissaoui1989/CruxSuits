namespace CruxSuits.Shared.DTOs.Persons.Address;

public sealed record AddressResponse
{
    public int Id { get; init; }
    public string AddressString { get; init; } = null!;
    public string PostalCode { get; init; } = null!;
    public string LocalityId { get; init; } = null!;
    public string? LocalityName { get; init; }
    public int? AddressTypeId { get; init; }
    public string? Note { get; init; }
}
