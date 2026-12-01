namespace CruxSuits.Services.Shared.Messaging;

public sealed class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string ConnectionUri { get; set; } = string.Empty;
}
