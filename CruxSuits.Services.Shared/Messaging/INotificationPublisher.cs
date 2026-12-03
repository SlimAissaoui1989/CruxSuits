namespace CruxSuits.Services.Shared.Messaging;

public interface INotificationPublisher
{
    Task PublishAsync<TNotification>(
        string notificationName,
        TNotification notification,
        CancellationToken cancellationToken = default)
        where TNotification : notnull;
}
