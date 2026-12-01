using CruxSuits.Services.Shared.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace CruxSuits.Services.Shared.Messaging;

internal sealed class RabbitMqNotificationWorker(
    IOptions<RabbitMqOptions> rabbitMq,
    ILanguageCatalogCache catalog,
    NotificationHandlerRegistry handlers,
    IServiceScopeFactory scopeFactory,
    ILogger<RabbitMqNotificationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionFactory = new ConnectionFactory
        {
            Uri = new Uri(rabbitMq.Value.ConnectionUri),
            AutomaticRecoveryEnabled = false
        };

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SubscribeAsync(connectionFactory, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Could not listen for language catalog changes. Retrying.");
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }

    private async Task SubscribeAsync(ConnectionFactory connectionFactory, CancellationToken cancellationToken)
    {
        await using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);
        var queueName = await DeclareAndBindQueueAsync(channel, cancellationToken);
        var unregistered = await StartConsumerAsync(channel, queueName, cancellationToken);

        // A reconnect may have missed a notification while this instance was offline.
        catalog.InvalidateLocal();
        await WaitForDisconnectAsync(connection, channel, unregistered, cancellationToken);
    }

    internal async Task<string> DeclareAndBindQueueAsync(IChannel channel, CancellationToken cancellationToken)
    {
        var queue = await channel.QueueDeclareAsync(string.Empty, durable: false, exclusive: true,
            autoDelete: true, cancellationToken: cancellationToken);
        foreach (var exchangeName in handlers.ExchangeNames)
        {
            await channel.ExchangeDeclareAsync(exchangeName, ExchangeType.Fanout,
                durable: true, autoDelete: false, cancellationToken: cancellationToken);
            await channel.QueueBindAsync(queue.QueueName, exchangeName, string.Empty,
                cancellationToken: cancellationToken);
        }
        return queue.QueueName;
    }

    internal async Task<Task> StartConsumerAsync(IChannel channel, string queueName, CancellationToken cancellationToken)
    {
        var unregistered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.UnregisteredAsync += (_, _) =>
        {
            unregistered.TrySetResult();
            return Task.CompletedTask;
        };
        consumer.ReceivedAsync += (_, message) => HandleNotificationAsync(channel, message);
        await channel.BasicConsumeAsync(queueName, autoAck: false, consumer, cancellationToken);
        return unregistered.Task;
    }

    internal async Task HandleNotificationAsync(IChannel channel, BasicDeliverEventArgs message)
    {
        var handler = handlers.Find(handlers.MicroserviceName, message.Exchange);
        if (handler is null)
        {
            logger.LogWarning("No notification handler registered for exchange {ExchangeName}.", message.Exchange);
            await channel.BasicRejectAsync(message.DeliveryTag, requeue: false, cancellationToken: message.CancellationToken);
            return;
        }

        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            await handler(scope.ServiceProvider, message.Body, message.CancellationToken);
        }
        catch (Exception exception) when (!message.CancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Notification handler failed for exchange {ExchangeName}.", message.Exchange);
            await channel.BasicRejectAsync(message.DeliveryTag, requeue: false, cancellationToken: message.CancellationToken);
            return;
        }

        await channel.BasicAckAsync(message.DeliveryTag, multiple: false, cancellationToken: message.CancellationToken);
    }

    internal static async Task WaitForDisconnectAsync(
        IConnection connection, IChannel channel, Task unregistered, CancellationToken cancellationToken)
    {
        while (channel.IsOpen && connection.IsOpen && !unregistered.IsCompleted)
        {
            var delay = Task.Delay(TimeSpan.FromSeconds(5), cancellationToken);
            await Task.WhenAny(unregistered, delay);
            cancellationToken.ThrowIfCancellationRequested();
        }
    }
}
