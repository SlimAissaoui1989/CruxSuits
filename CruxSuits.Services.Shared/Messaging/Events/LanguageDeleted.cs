namespace CruxSuits.Services.Shared.Messaging.Events;

public sealed record LanguageDeleted(Guid EventId, string LanguageId, DateTimeOffset DeletedAtUtc)
{
    public const string ExchangeName = "cruxsuits.language.deleted";
}
