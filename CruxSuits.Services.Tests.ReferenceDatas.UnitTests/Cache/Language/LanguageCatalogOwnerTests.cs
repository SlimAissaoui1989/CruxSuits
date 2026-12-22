using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Cache.Language;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Cache.Language;

public sealed class LanguageCatalogOwnerTests
{
    private const string Key = "test:languages";
    private readonly MemoryCache memory = new(new MemoryCacheOptions());
    private readonly Mock<IDistributedCache> redis = new();
    private readonly Mock<ILanguageRepository> repository = new();
    private readonly LanguageResponse[] languages = [
        new() { Id = "fr", EnglishName = "French", NativeName = "Français" },
        new() { Id = "en", EnglishName = "English", NativeName = "English" }
    ];

    private LanguageCatalogOwner CreateOwner(INotificationPublisher? publisher = null, CatalogNotificationWorker? worker = null)
    {
        var services = new ServiceCollection().AddScoped<ILanguageRepository>(_ => repository.Object).BuildServiceProvider();
        return new LanguageCatalogOwner(memory, redis.Object, Key, TimeSpan.FromMinutes(5), TimeSpan.FromHours(3),
            NullLogger.Instance, services.GetRequiredService<IServiceScopeFactory>(), publisher, worker);
    }

    [Fact]
    public async Task GetAsync_RedisHit_PopulatesMemoryWithoutDatabaseRead()
    {
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(languages));
        Assert.Equal(languages, await CreateOwner().GetAsync(TestContext.Current.CancellationToken));
        Assert.True(memory.TryGetValue(Key, out _));
        repository.VerifyNoOtherCalls();
        redis.Verify(c => c.GetAsync(Key, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_ColdCache_LoadsDatabaseAndWritesRedisAndMemory()
    {
        byte[]? bytes = null;
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()))
            .Callback<string, byte[], DistributedCacheEntryOptions, CancellationToken>((_, b, _, _) => bytes = b).Returns(Task.CompletedTask);
        repository.Setup(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>())).ReturnsAsync(languages.ToList());
        Assert.Equal(languages, await CreateOwner().GetAsync(TestContext.Current.CancellationToken));
        Assert.Equal(languages, JsonSerializer.Deserialize<LanguageResponse[]>(bytes!));
        Assert.True(memory.TryGetValue(Key, out _));
        repository.Verify(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>()), Times.Once);
        redis.Verify(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_MemoryHit_AvoidsRedis()
    {
        memory.Set(Key, languages);
        Assert.Equal(languages, await CreateOwner().GetAsync(TestContext.Current.CancellationToken));
        redis.VerifyNoOtherCalls();
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAsync_EmptyRedisSnapshot_IsValidHit()
    {
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(Array.Empty<LanguageResponse>()));
        Assert.Empty(await CreateOwner().GetAsync(TestContext.Current.CancellationToken));
        Assert.True(memory.TryGetValue(Key, out _));
        repository.VerifyNoOtherCalls();
        redis.Verify(c => c.GetAsync(Key, It.IsAny<CancellationToken>()), Times.Once);
        redis.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task RefreshAsync_PublishesDatabaseProjectionWithTtlAndMemorySnapshot()
    {
        byte[]? bytes = null;
        repository.Setup(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>())).ReturnsAsync(languages.ToList());
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()))
            .Callback<string, byte[], DistributedCacheEntryOptions, CancellationToken>((_, b, o, _) => { bytes = b; Assert.Equal(TimeSpan.FromHours(3), o.AbsoluteExpirationRelativeToNow); }).Returns(Task.CompletedTask);
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).Returns(() => Task.FromResult<byte[]?>(bytes));
        var owner = CreateOwner();
        await owner.RefreshAsync(await owner.GetFromDataSourceAsync(TestContext.Current.CancellationToken), TestContext.Current.CancellationToken);
        Assert.Equal(languages, JsonSerializer.Deserialize<LanguageResponse[]>(bytes!));
        Assert.True(memory.TryGetValue(Key, out LanguageResponse[]? cached));
        Assert.Equal(languages, cached);
        repository.Verify(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>()), Times.Once);
        redis.Verify(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Once);
        redis.Verify(c => c.GetAsync(Key, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_DatabaseFailure_DoesNotWriteRedis()
    {
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        repository.Setup(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("Database unavailable"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => CreateOwner().GetAsync(TestContext.Current.CancellationToken));
        Assert.False(memory.TryGetValue(Key, out _));
        redis.Verify(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public async Task RedisWriteFailure_PropagatesAndLeavesMemoryUntouched(bool refresh)
    {
        var owner = CreateOwner();
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException());
        repository.Setup(r => r.GetAllAsync<LanguageResponse>(null, It.IsAny<CancellationToken>())).ReturnsAsync(languages.ToList());
        if (refresh) { var snapshot = await owner.GetFromDataSourceAsync(TestContext.Current.CancellationToken); await Assert.ThrowsAsync<InvalidOperationException>(() => owner.RefreshAsync(snapshot, TestContext.Current.CancellationToken)); }
        else await Assert.ThrowsAsync<InvalidOperationException>(() => owner.GetAsync(TestContext.Current.CancellationToken));
        Assert.False(memory.TryGetValue(Key, out _));
    }

    [Fact]
    public async Task RefreshAsync_NotifiesOnlyAfterRedisWriteAndReadback()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var notified = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var publisher = new Mock<INotificationPublisher>();
        publisher.Setup(p => p.PublishAsync(LanguageCatalogChanged.ExchangeName, It.IsAny<LanguageCatalogChanged>(), It.IsAny<CancellationToken>())).Callback(() => notified.TrySetResult()).Returns(Task.CompletedTask);
        using var worker = new CatalogNotificationWorker(NullLogger<CatalogNotificationWorker>.Instance);
        await worker.StartAsync(TestContext.Current.CancellationToken);
        byte[]? bytes = null;
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>())).Returns<string, byte[], DistributedCacheEntryOptions, CancellationToken>(async (_, b, _, _) => { bytes = b; started.TrySetResult(); await release.Task; });
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).Returns(() => Task.FromResult<byte[]?>(bytes));
        try
        {
            var refresh = CreateOwner(publisher.Object, worker).RefreshAsync(languages, TestContext.Current.CancellationToken);
            await started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            publisher.VerifyNoOtherCalls();
            release.SetResult();
            await refresh.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            await notified.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            publisher.Verify(p => p.PublishAsync(LanguageCatalogChanged.ExchangeName, It.IsAny<LanguageCatalogChanged>(), It.IsAny<CancellationToken>()), Times.Once);
        }
        finally { release.TrySetResult(); await worker.StopAsync(CancellationToken.None); }
    }

    [Fact]
    public async Task RefreshAsync_BrokerRetryDoesNotRepeatRedisOrUseRequestCancellation()
    {
        var complete = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var publisher = new Mock<INotificationPublisher>(); var attempts = 0;
        publisher.Setup(p => p.PublishAsync(LanguageCatalogChanged.ExchangeName, It.IsAny<LanguageCatalogChanged>(), It.IsAny<CancellationToken>()))
            .Callback<string, LanguageCatalogChanged, CancellationToken>((_, _, token) => { Assert.False(token.IsCancellationRequested); if (Interlocked.Increment(ref attempts) == 2) complete.TrySetResult(); })
            .Returns(() => Volatile.Read(ref attempts) == 1 ? Task.FromException(new InvalidOperationException()) : Task.CompletedTask);
        using var worker = new CatalogNotificationWorker(NullLogger<CatalogNotificationWorker>.Instance);
        await worker.StartAsync(TestContext.Current.CancellationToken);
        var writes = 0;
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>())).Callback(() => writes++).Returns(Task.CompletedTask);
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).ReturnsAsync(JsonSerializer.SerializeToUtf8Bytes(languages));
        using var request = new CancellationTokenSource();
        try
        {
            await CreateOwner(publisher.Object, worker).RefreshAsync(languages, request.Token).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);
            request.Cancel(); await complete.Task.WaitAsync(TimeSpan.FromSeconds(15), TestContext.Current.CancellationToken);
            Assert.Equal(2, attempts); Assert.Equal(1, writes); repository.VerifyNoOtherCalls();
        }
        finally { await worker.StopAsync(CancellationToken.None); }
    }

    [Fact]
    public async Task RefreshAsync_SerializesOverlappingSnapshotsAndKeepsLatest()
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var writes = new List<LanguageResponse[]>();
        redis.Setup(c => c.SetAsync(Key, It.IsAny<byte[]>(), It.IsAny<DistributedCacheEntryOptions>(), It.IsAny<CancellationToken>())).Returns<string, byte[], DistributedCacheEntryOptions, CancellationToken>(async (_, b, _, _) => { lock (writes) writes.Add(JsonSerializer.Deserialize<LanguageResponse[]>(b)!); if (writes.Count == 1) { started.TrySetResult(); await release.Task; } });
        redis.Setup(c => c.GetAsync(Key, It.IsAny<CancellationToken>())).Returns(() => { lock (writes) return Task.FromResult<byte[]?>(JsonSerializer.SerializeToUtf8Bytes(writes[^1])); });
        var owner = CreateOwner(); var newer = new[] { languages[1] }; var first = owner.RefreshAsync(languages, TestContext.Current.CancellationToken);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken); var second = owner.RefreshAsync(newer, TestContext.Current.CancellationToken);
        try { lock (writes) Assert.Single(writes); release.SetResult(); await Task.WhenAll(first, second).WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken); lock (writes) Assert.Equal(newer, writes[^1]); Assert.True(memory.TryGetValue(Key, out LanguageResponse[]? cached)); Assert.Equal(newer, cached); }
        finally { release.TrySetResult(); }
    }
}



