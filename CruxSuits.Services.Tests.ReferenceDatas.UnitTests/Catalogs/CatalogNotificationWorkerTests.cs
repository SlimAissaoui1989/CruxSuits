using CruxSuits.Services.Shared.Catalogs;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Catalogs;

public sealed class CatalogNotificationWorkerTests
{
    [Fact]
    public async Task StartAsync_InvokesEachDistinctScheduledKeyOnce()
    {
        using var worker = new CatalogNotificationWorker(NullLogger<CatalogNotificationWorker>.Instance);
        var first = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var second = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstCalls = 0;
        var secondCalls = 0;
        Task NotifyFirst(CancellationToken _) { Interlocked.Increment(ref firstCalls); first.TrySetResult(); return Task.CompletedTask; }
        Task NotifySecond(CancellationToken _) { Interlocked.Increment(ref secondCalls); second.TrySetResult(); return Task.CompletedTask; }

        worker.Schedule("languages", NotifyFirst);
        worker.Schedule("languages", NotifyFirst);
        worker.Schedule("countries", NotifySecond);
        try
        {
            await worker.StartAsync(CancellationToken.None);
            await Task.WhenAll(first.Task, second.Task).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            Assert.Equal(1, firstCalls);
            Assert.Equal(1, secondCalls);
        }
        finally { await worker.StopAsync(CancellationToken.None); }
    }

    [Fact]
    public async Task ScheduleWhileKeyIsActive_PreservesFreshPendingNotification()
    {
        using var worker = new CatalogNotificationWorker(NullLogger<CatalogNotificationWorker>.Instance);
        var firstStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var releaseFirst = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var secondCompleted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        Task Notify(CancellationToken _) => Interlocked.Increment(ref calls) switch
        {
            1 => BlockFirstAsync(),
            _ => CompleteSecond()
        };
        async Task BlockFirstAsync() { firstStarted.TrySetResult(); await releaseFirst.Task; }
        Task CompleteSecond() { secondCompleted.TrySetResult(); return Task.CompletedTask; }

        worker.Schedule("languages", Notify);
        try
        {
            await worker.StartAsync(CancellationToken.None);
            await firstStarted.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            worker.Schedule("languages", Notify);
            releaseFirst.SetResult();
            await secondCompleted.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            Assert.Equal(2, calls);
        }
        finally
        {
            releaseFirst.TrySetResult();
            await worker.StopAsync(CancellationToken.None);
        }
    }
}

