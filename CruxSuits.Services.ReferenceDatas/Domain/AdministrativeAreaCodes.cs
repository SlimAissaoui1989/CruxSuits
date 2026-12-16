namespace CruxSuits.Services.ReferenceDatas.Domain;

public static class AdministrativeAreaCodes
{
    public static bool IsValid(string? code) =>
        code is { Length: >= 2 and <= 3 } && code.All(c => c is >= 'A' and <= 'Z');
}
