using System.Text.Json;
using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;

public sealed class OutboxMessageRepository : ReferenceDataEntityRepository<OutboxMessage, Guid>, IOutboxMessageRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly IReferenceDataUnitOfWork _unitOfWork;

    public OutboxMessageRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
        : base(unitOfWork, mapper)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OutboxMessage> EnqueueAsync<TEvent>(
        Guid eventId,
        string exchangeName,
        TEvent notification,
        DateTimeOffset occurredAtUtc,
        CancellationToken cancellationToken = default) where TEvent : notnull
    {
        var message = new OutboxMessage
        {
            Id = eventId,
            ExchangeName = exchangeName,
            Payload = JsonSerializer.Serialize(notification, SerializerOptions),
            OccurredAtUtc = occurredAtUtc
        };
        return await AddAsync(message, cancellationToken);
    }

    public Task<List<OutboxMessage>> GetPendingBatchAsync(int batchSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(batchSize);
        return _unitOfWork.DbContext.Set<OutboxMessage>()
            .OrderBy(message => message.OccurredAtUtc)
            .ThenBy(message => message.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken);
    }
}
