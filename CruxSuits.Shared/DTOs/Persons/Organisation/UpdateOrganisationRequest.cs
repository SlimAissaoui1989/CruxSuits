using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.Organisation;

public sealed record UpdateOrganisationRequest
{
    [Required, MaxLength(250)]
    public string DisplayName { get; set; } = null!;

    [MaxLength(100)]
    public string? AlternateName { get; set; }

    [Range(1, int.MaxValue)]
    public int OrganisationTypeId { get; set; }
}
