namespace CruxSuits.Shared.DTOs.ReferenceDatas.Locality;

public sealed record LocalityResponse
{
    public string Id { get; set; } = null!;
    public string? Name { get; set; }
    public string AdministrativeAreaId { get; set; } = null!;
    public string Code { get; set; } = null!;
}
