namespace CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;

public sealed record AdministrativeAreaResponse
{
    public string Id { get; set; } = null!;
    public string? Name { get; set; }
    public string CountryId { get; set; } = null!;
    public string Code { get; set; } = null!;
}
