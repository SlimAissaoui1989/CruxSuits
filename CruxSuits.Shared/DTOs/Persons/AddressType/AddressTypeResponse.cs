namespace CruxSuits.Shared.DTOs.Persons.AddressType;

public sealed record AddressTypeResponse
{
    public int Id { get; init; }

    public string? Name { get; init; }

    public bool IsNaturalPersonAddressType { get; init; }

    public bool IsOrganisationAddressType { get; init; }
}
