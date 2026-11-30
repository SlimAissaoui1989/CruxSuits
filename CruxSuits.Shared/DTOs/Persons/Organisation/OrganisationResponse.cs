namespace CruxSuits.Shared.DTOs.Persons.Organisation;

public sealed record OrganisationResponse
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = null!;
    public string? AlternateName { get; set; }
    public int OrganisationTypeId { get; set; }
}
