namespace CruxSuits.Services.Persons.Domain;

public static class BankAccountTypeNameRule
{
    public static bool IsValid(string? name) => !string.IsNullOrWhiteSpace(name) && name.Length <= 250;
}
