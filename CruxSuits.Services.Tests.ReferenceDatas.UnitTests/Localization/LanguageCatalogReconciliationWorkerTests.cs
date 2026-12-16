using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.ReferenceDatas.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Localization;

public sealed class LanguageCatalogReconciliationWorkerTests
{
    [Fact]
    public async Task New_worker_reconciles_on_startup_after_previous_process_stops()
    {
        var repository = new Mock<ILanguageRepository>();
        var provider = new Mock<ILanguageCatalogProvider>();
        var refreshed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        provider.Setup(value => value.RefreshAsync(repository.Object, It.IsAny<CancellationToken>()))
            .Callback(() =>
            {
                if (Interlocked.Increment(ref calls) == 2)
                    refreshed.TrySetResult();
            })
            .Returns(Task.CompletedTask);

        await using var services = new ServiceCollection()
            .AddScoped<ILanguageRepository>(_ => repository.Object)
            .AddScoped<ILanguageCatalogProvider>(_ => provider.Object)
            .BuildServiceProvider();
        var scopes = services.GetRequiredService<IServiceScopeFactory>();

        using (var first = new LanguageCatalogReconciliationWorker(
            scopes, NullLogger<LanguageCatalogReconciliationWorker>.Instance))
        {
            await first.StartAsync(TestContext.Current.CancellationToken);
            await WaitForCallsAsync(() => Volatile.Read(ref calls) >= 1);
            await first.StopAsync(TestContext.Current.CancellationToken);
        }

        using (var restarted = new LanguageCatalogReconciliationWorker(
            scopes, NullLogger<LanguageCatalogReconciliationWorker>.Instance))
        {
            await restarted.StartAsync(TestContext.Current.CancellationToken);
            await refreshed.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            await restarted.StopAsync(TestContext.Current.CancellationToken);
        }

        Assert.Equal(2, calls);
    }

    private static async Task WaitForCallsAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!condition() && DateTime.UtcNow < deadline)
            await Task.Delay(10, TestContext.Current.CancellationToken);
        Assert.True(condition());
    }
}
