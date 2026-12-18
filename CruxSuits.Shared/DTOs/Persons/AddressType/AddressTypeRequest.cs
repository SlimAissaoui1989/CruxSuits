namespace CruxSuits.Shared.DTOs.Persons.AddressType;

public record AddressTypeRequest
{
    public bool IsNaturalPersonAddressType { get; init; }

    public bool IsOrganisationAddressType { get; init; }

}
