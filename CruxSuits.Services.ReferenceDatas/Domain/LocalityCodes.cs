namespace CruxSuits.Services.ReferenceDatas.Domain;

public static class LocalityCodes
{
    public static bool IsValid(string? code) =>
        code is { Length: >= 3 and <= 4 } && code.All(c => c is >= 'A' and <= 'Z');

    public static bool FitsIdentifier(string administrativeAreaId, string code) =>
        administrativeAreaId.Length + 1 + code.Length <= 11;
}
