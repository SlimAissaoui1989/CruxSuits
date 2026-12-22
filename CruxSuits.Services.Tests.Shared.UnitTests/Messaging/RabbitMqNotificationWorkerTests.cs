using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.Messaging;

public sealed class RabbitMqNotificationWorkerTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task HandleNotificationAsync_AcknowledgesOnlySuccessfulHandler(bool fails)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var overrides = new NotificationHandlerOverrides();
        overrides.Set("persons", LanguageCatalogChanged.ExchangeName, (_, body, _) =>
        {
            Assert.Equal("event"u8.ToArray(), body.ToArray());
            return completion.Task;
        });
        var registry = new NotificationHandlerRegistry("persons", overrides, [new NotificationSubscription(LanguageCatalogChanged.ExchangeName, (_, _, _) => Task.CompletedTask, _ => Task.CompletedTask)]);
        using var services = new ServiceCollection().BuildServiceProvider();
        using var worker = new RabbitMqNotificationWorker(Options.Create(new RabbitMqOptions()),
            registry, registry, services.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<RabbitMqNotificationWorker>.Instance);
        var channel = new Mock<IChannel>();
        var delivery = worker.HandleNotificationAsync(channel.Object, CreateDelivery(LanguageCatalogChanged.ExchangeName));
        channel.VerifyNoOtherCalls();

        if (fails)
            completion.SetException(new InvalidOperationException("Handler failed"));
        else
            completion.SetResult();
        await delivery.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        channel.Verify(value => value.BasicAckAsync(1, false, CancellationToken.None), fails ? Times.Never() : Times.Once());
        channel.Verify(value => value.BasicRejectAsync(1, false, CancellationToken.None), fails ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task HandleNotificationAsync_RejectsUnknownExchangeWithoutAcknowledging()
    {
        var registry = new NotificationHandlerRegistry("persons", new NotificationHandlerOverrides());
        using var worker = CreateWorker(registry);
        var channel = new Mock<IChannel>();

        await worker.HandleNotificationAsync(channel.Object, CreateDelivery("unknown.exchange"));

        channel.Verify(value => value.BasicRejectAsync(1, false, CancellationToken.None), Times.Once);
        channel.VerifyNoOtherCalls();
    }

    private static BasicDeliverEventArgs CreateDelivery(string exchangeName) =>
        new("consumer", 1, false, exchangeName, "", new BasicProperties(), "event"u8.ToArray(), CancellationToken.None);

    [Fact]
    public async Task DeclareAndBindQueueAsync_BindsOnlyRegisteredExchanges()
    {
        static Task Override(IServiceProvider services, ReadOnlyMemory<byte> body, CancellationToken token) =>
            Task.CompletedTask;

        var overrides = new NotificationHandlerOverrides();
        overrides.Set("persons", LanguageCatalogChanged.ExchangeName, Override);
        overrides.Set("persons", "persons.only", Override);
        var registry = new NotificationHandlerRegistry("persons", overrides, [new NotificationSubscription(LanguageCatalogChanged.ExchangeName, (_, _, _) => Task.CompletedTask, _ => Task.CompletedTask)]);
        var channel = new Mock<IChannel>();
        var bound = new List<string>();
        channel.Setup(value => value.QueueDeclareAsync("", false, true, true, null, false, false, CancellationToken.None))
            .ReturnsAsync(new QueueDeclareOk("instance-queue", 0, 0));
        channel.Setup(value => value.QueueBindAsync("instance-queue", It.IsAny<string>(), "", null, false, CancellationToken.None))
            .Callback<string, string, string, IDictionary<string, object?>?, bool, CancellationToken>(
                (_, exchange, _, _, _, _) => bound.Add(exchange))
            .Returns(Task.CompletedTask);
        using var worker = CreateWorker(registry);

        Assert.Equal("instance-queue", await worker.DeclareAndBindQueueAsync(channel.Object, CancellationToken.None));
        Assert.Equal(LanguageCatalogChanged.ExchangeName, Assert.Single(bound));
        channel.Verify(value => value.QueueBindAsync("instance-queue", LanguageCatalogChanged.ExchangeName, "", null, false,
            CancellationToken.None), Times.Once);
        channel.Verify(value => value.QueueBindAsync(It.IsAny<string>(), "persons.only", It.IsAny<string>(),
            It.IsAny<IDictionary<string, object?>?>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
        Assert.Equal((NotificationHandler)Override, registry.Find("persons", LanguageCatalogChanged.ExchangeName));
        Assert.NotEqual((NotificationHandler)Override, registry.Find("other", LanguageCatalogChanged.ExchangeName));
        Assert.NotNull(registry.Find("other", LanguageCatalogChanged.ExchangeName));
        Assert.Null(registry.Find("persons", "persons.only"));
    }

    [Fact]
    public async Task BrokerCancellation_EndsSubscriptionWhileConnectionAndChannelAreOpen()
    {
        var channel = new Mock<IChannel>();
        var connection = new Mock<IConnection>();
        channel.SetupGet(value => value.IsOpen).Returns(true);
        connection.SetupGet(value => value.IsOpen).Returns(true);
        IAsyncBasicConsumer? consumer = null;
        channel.Setup(value => value.BasicConsumeAsync("queue", false, "", false, false, null,
                It.IsAny<IAsyncBasicConsumer>(), CancellationToken.None))
            .Callback<string, bool, string, bool, bool, IDictionary<string, object?>?, IAsyncBasicConsumer, CancellationToken>(
                (_, _, _, _, _, _, callback, _) => consumer = callback)
            .ReturnsAsync("tag");
        using var worker = CreateWorker(new NotificationHandlerRegistry("persons", new NotificationHandlerOverrides()));
        var unregistered = await worker.StartConsumerAsync(channel.Object, "queue", CancellationToken.None);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        var subscription = RabbitMqNotificationWorker.WaitForDisconnectAsync(
            connection.Object, channel.Object, unregistered, timeout.Token);

        Assert.False(subscription.IsCompleted);
        Assert.NotNull(consumer);
        await consumer.HandleBasicConsumeOkAsync("tag", CancellationToken.None);
        await consumer.HandleBasicCancelAsync("tag", CancellationToken.None);
        await subscription;
    }

    private static RabbitMqNotificationWorker CreateWorker(NotificationHandlerRegistry registry) =>
        new(Options.Create(new RabbitMqOptions()), registry, registry,
            Mock.Of<IServiceScopeFactory>(), NullLogger<RabbitMqNotificationWorker>.Instance);
}



