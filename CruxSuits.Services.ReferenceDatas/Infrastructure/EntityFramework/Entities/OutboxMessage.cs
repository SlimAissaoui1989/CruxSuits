using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;

public sealed class OutboxMessage : EntityBase<Guid>
{
    public string ExchangeName { get; set; } = null!;
    public string Payload { get; set; } = null!;
    public DateTimeOffset OccurredAtUtc { get; set; }
}
