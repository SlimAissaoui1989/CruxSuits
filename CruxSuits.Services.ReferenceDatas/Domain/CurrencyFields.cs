namespace CruxSuits.Services.ReferenceDatas.Domain;

public static class CurrencyFields
{
    public static bool IsValidId(string? id) => id is { Length: > 0 and <= 3 };
    public static bool IsValidNumericCode(string? code) => code is { Length: > 0 and <= 3 };
    public static bool IsValidSeparator(char separator) => separator is '.' or ',';
    public static bool IsValidSymbol(string? symbol) => symbol is null || symbol.Length <= 10;
}
