namespace CruxSuits.Services.Persons.Domain;

public static class AddressTypeNameRule
{
    public static bool IsAllowed(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length <= 250;
}
