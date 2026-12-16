namespace CruxSuits.Services.ReferenceDatas.Domain;

/// <summary>Format rules for the three codes identifying a country in this catalog.</summary>
public static class CountryCodes
{
    public static bool IsValidId(string? value) =>
        value is { Length: 2 } && value.All(char.IsAsciiLetter);

    public static bool IsValidAlpha3(string? value) =>
        value is { Length: 3 } && value.All(char.IsAsciiLetter);

    public static bool IsValidNumeric(string? value) =>
        value is { Length: 3 } && value.All(char.IsAsciiDigit);
}
