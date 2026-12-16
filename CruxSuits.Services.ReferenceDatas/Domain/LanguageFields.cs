namespace CruxSuits.Services.ReferenceDatas.Domain;

public static class LanguageFields
{
    public static bool IsValidId(string? id) => id is { Length: > 0 and <= 2 };
    public static bool IsValidName(string? name) => name is { Length: > 0 and <= 100 };
}
