namespace CruxSuits.Shared.DTOs.Persons.NaturalPerson;

public sealed record NaturalPersonResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
