using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.AddressTypeName;

public sealed record UpdateAddressTypeNameRequest
{
    [Required]
    [MaxLength(250)]
    public string Name { get; init; } = null!;
}
