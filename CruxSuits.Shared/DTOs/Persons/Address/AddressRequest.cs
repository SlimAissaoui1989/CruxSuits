using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.Address;

public record AddressRequest
{
    [Required, MaxLength(250)]
    public string AddressString { get; init; } = null!;

    [Required, MaxLength(10)]
    public string PostalCode { get; init; } = null!;

    [Required, MaxLength(11)]
    public string LocalityId { get; init; } = null!;

    [Range(1, int.MaxValue)]
    public int AddressTypeId { get; init; }

    [MaxLength(255)]
    public string? Note { get; init; }
}
