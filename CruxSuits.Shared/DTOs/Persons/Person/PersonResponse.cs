namespace CruxSuits.Shared.DTOs.Persons.Person;

public sealed record PersonResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
