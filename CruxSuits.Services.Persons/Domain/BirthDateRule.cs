namespace CruxSuits.Services.Persons.Domain;

public static class BirthDateRule
{
    public static bool IsAllowed(DateOnly? birthDate, DateOnly today) =>
        birthDate is null || birthDate.Value < today;
}
