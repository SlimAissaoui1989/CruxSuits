using System.Text.Json;
using CruxSuits.Services.Shared.Messaging;
using Moq;
using RabbitMQ.Client;
using Xunit;

namespace CruxSuits.Services.Shared.Tests.UnitTests.Messaging;

public sealed class RabbitMqNotificationPublisherTests
{
    private const string Exchange = "catalog.changed";

    [Fact]
    public async Task PublishAsync_DeclaresFanoutAndAwaitsMandatoryPersistentPublish()
    {
        var confirms = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var channel = new Mock<IChannel>();
        var connection = new Mock<IConnection>();
        channel.SetupGet(value => value.IsOpen).Returns(true);
        connection.SetupGet(value => value.IsOpen).Returns(true);
        connection.Setup(value => value.CreateChannelAsync(It.Is<CreateChannelOptions>(options =>
                options.PublisherConfirmationsEnabled && options.PublisherConfirmationTrackingEnabled), CancellationToken.None))
            .ReturnsAsync(channel.Object);
        channel.Setup(value => value.BasicPublishAsync(Exchange, "", true, It.IsAny<BasicProperties>(),
                It.IsAny<ReadOnlyMemory<byte>>(), CancellationToken.None))
            .Callback<string, string, bool, BasicProperties, ReadOnlyMemory<byte>, CancellationToken>(
                (_, _, _, properties, body, _) =>
                {
                    channel.Verify(value => value.ExchangeDeclareAsync(Exchange, ExchangeType.Fanout,
                        true, false, null, false, false, CancellationToken.None), Times.AtLeastOnce);
                    Assert.Equal("application/json", properties.ContentType);
                    Assert.True(properties.Persistent);
                    Assert.Equal(Exchange, properties.Type);
                    using var json = JsonDocument.Parse(body);
                    Assert.Equal(4, json.RootElement.GetProperty("version").GetInt32());
                })
            .Returns(() => new ValueTask(confirms.Task));
        var connections = 0;
        await using var publisher = new RabbitMqNotificationPublisher(_ =>
        {
            connections++;
            return Task.FromResult(connection.Object);
        });

        var pending = publisher.PublishAsync(Exchange, new { Version = 4 }, CancellationToken.None);
        Assert.False(pending.IsCompleted);
        confirms.SetResult();
        await pending.WaitAsync(TimeSpan.FromSeconds(5), CancellationToken.None);
        await publisher.PublishAsync(Exchange, new { Version = 4 }, CancellationToken.None);

        Assert.Equal(1, connections);
        channel.Verify(value => value.BasicPublishAsync(Exchange, "", true, It.IsAny<BasicProperties>(),
            It.IsAny<ReadOnlyMemory<byte>>(), CancellationToken.None), Times.Exactly(2));
    }

    [Fact]
    public async Task PublishAsync_PropagatesBrokerFailureAndCanRetry()
    {
        var channel = new Mock<IChannel>();
        var connection = new Mock<IConnection>();
        channel.SetupGet(value => value.IsOpen).Returns(true);
        connection.Setup(value => value.CreateChannelAsync(It.IsAny<CreateChannelOptions>(), CancellationToken.None))
            .ReturnsAsync(channel.Object);
        var failure = new InvalidOperationException("Broker rejected publication");
        channel.SetupSequence(value => value.BasicPublishAsync(Exchange, "", true, It.IsAny<BasicProperties>(),
                It.IsAny<ReadOnlyMemory<byte>>(), CancellationToken.None))
            .Returns(new ValueTask(Task.FromException(failure)))
            .Returns(ValueTask.CompletedTask);
        await using var publisher = new RabbitMqNotificationPublisher(_ => Task.FromResult(connection.Object));

        Assert.Same(failure, await Assert.ThrowsAsync<InvalidOperationException>(
            () => publisher.PublishAsync(Exchange, new { Version = 1 }, CancellationToken.None)));
        await publisher.PublishAsync(Exchange, new { Version = 2 }, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PublishAsync_WhenConnectionAndChannelClose_ReplacesBoth()
    {
        var oldConnection = new Mock<IConnection>();
        var oldChannel = new Mock<IChannel>();
        var newConnection = new Mock<IConnection>();
        var newChannel = new Mock<IChannel>();
        var open = true;
        oldConnection.SetupGet(value => value.IsOpen).Returns(() => open);
        oldChannel.SetupGet(value => value.IsOpen).Returns(() => open);
        oldConnection.Setup(value => value.CreateChannelAsync(It.IsAny<CreateChannelOptions>(), CancellationToken.None))
            .ReturnsAsync(oldChannel.Object);
        newConnection.Setup(value => value.CreateChannelAsync(It.IsAny<CreateChannelOptions>(), CancellationToken.None))
            .ReturnsAsync(newChannel.Object);
        var connections = new Queue<IConnection>([oldConnection.Object, newConnection.Object]);
        await using var publisher = new RabbitMqNotificationPublisher(_ => Task.FromResult(connections.Dequeue()));

        await publisher.PublishAsync(Exchange, new { Version = 1 }, CancellationToken.None);
        open = false;
        await publisher.PublishAsync(Exchange, new { Version = 2 }, CancellationToken.None);

        Assert.Empty(connections);
        oldChannel.Verify(value => value.DisposeAsync(), Times.Once);
        oldConnection.Verify(value => value.DisposeAsync(), Times.Once);
        newConnection.Verify(value => value.CreateChannelAsync(It.IsAny<CreateChannelOptions>(), CancellationToken.None), Times.Once);
        newChannel.Verify(value => value.ExchangeDeclareAsync(Exchange, ExchangeType.Fanout, true,
            false, null, false, false, CancellationToken.None), Times.Once);
        newChannel.Verify(value => value.BasicPublishAsync(Exchange, "", true, It.IsAny<BasicProperties>(),
            It.IsAny<ReadOnlyMemory<byte>>(), CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task PublishAsync_RejectsBlankExchangeAndDisposedPublisherWithoutConnecting()
    {
        var publisher = new RabbitMqNotificationPublisher(_ => throw new InvalidOperationException("Unexpected connection"));
        await Assert.ThrowsAsync<ArgumentException>(() => publisher.PublishAsync(" ", new object(), TestContext.Current.CancellationToken));
        await publisher.DisposeAsync();
        await publisher.DisposeAsync();
        await Assert.ThrowsAsync<ObjectDisposedException>(() => publisher.PublishAsync(Exchange, new object(), TestContext.Current.CancellationToken));
    }
}
