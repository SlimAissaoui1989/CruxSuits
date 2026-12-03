using System.Text.Json;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace CruxSuits.Services.Shared.Messaging;

internal sealed class RabbitMqNotificationPublisher : INotificationPublisher, IAsyncDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private readonly Func<CancellationToken, Task<IConnection>> _connect;
    private readonly SemaphoreSlim _gate = new(1);
    private IConnection? _connection;
    private IChannel? _channel;
    private bool _disposed;

    public RabbitMqNotificationPublisher(IOptions<RabbitMqOptions> options)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(options.Value.ConnectionUri),
            AutomaticRecoveryEnabled = false
        };
        _connect = token => factory.CreateConnectionAsync(token);
    }

    internal RabbitMqNotificationPublisher(Func<CancellationToken, Task<IConnection>> connect) =>
        _connect = connect;

    public async Task PublishAsync<TNotification>(
        string notificationName,
        TNotification notification,
        CancellationToken cancellationToken = default)
        where TNotification : notnull
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(notificationName);
        ArgumentNullException.ThrowIfNull(notification);
        var body = JsonSerializer.SerializeToUtf8Bytes(notification, SerializerOptions);

        await _gate.WaitAsync(cancellationToken);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_channel is not { IsOpen: true })
            {
                if (_channel is not null)
                    await _channel.DisposeAsync();

                if (_connection is not { IsOpen: true })
                {
                    if (_connection is not null)
                        await _connection.DisposeAsync();

                    _connection = await _connect(cancellationToken);
                }

                _channel = await _connection.CreateChannelAsync(
                    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
                    cancellationToken);
            }

            await _channel.ExchangeDeclareAsync(notificationName, ExchangeType.Fanout,
                durable: true, autoDelete: false, cancellationToken: cancellationToken);

            var properties = new BasicProperties
            {
                ContentType = "application/json",
                Persistent = true,
                Type = notificationName
            };
            await _channel.BasicPublishAsync(notificationName, string.Empty, mandatory: true,
                properties, body, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (_disposed)
                return;

            _disposed = true;
            try
            {
                if (_channel is not null)
                    await _channel.DisposeAsync();
            }
            finally
            {
                if (_connection is not null)
                    await _connection.DisposeAsync();
            }
        }
        finally
        {
            _gate.Release();
        }
    }
}
