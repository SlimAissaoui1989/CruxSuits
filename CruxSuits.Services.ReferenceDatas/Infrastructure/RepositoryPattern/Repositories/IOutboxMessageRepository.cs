using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;

public interface IOutboxMessageRepository : IReferenceDataEntityRepository<OutboxMessage, Guid>
{
    Task<OutboxMessage> EnqueueAsync<TEvent>(
        Guid eventId,
        string exchangeName,
        TEvent notification,
        DateTimeOffset occurredAtUtc,
        CancellationToken cancellationToken = default) where TEvent : notnull;

    Task<List<OutboxMessage>> GetPendingBatchAsync(int batchSize, CancellationToken cancellationToken = default);
}
