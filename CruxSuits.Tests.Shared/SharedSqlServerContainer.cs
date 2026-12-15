using Testcontainers.MsSql;

namespace CruxSuits.Tests.Shared;

internal static class SharedSqlServerContainer
{
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static MsSqlContainer? _container;
    private static string? _image;
    private static int _leaseCount;

    internal static async Task<SharedSqlServerContainerLease> AcquireAsync(
        string image,
        CancellationToken cancellationToken)
    {
        await Gate.WaitAsync(cancellationToken);
        try
        {
            if (_container is null)
            {
                var container = new MsSqlBuilder(image).Build();
                try
                {
                    await container.StartAsync(cancellationToken);
                }
                catch
                {
                    try
                    {
                        await container.DisposeAsync();
                    }
                    catch
                    {
                        // Preserve the startup failure while ensuring a failed container is not retained.
                    }

                    throw;
                }

                _container = container;
                _image = image;
            }
            else if (!string.Equals(_image, image, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"The shared SQL Server container is already using image '{_image}', but this fixture requested '{image}'.");
            }

            _leaseCount++;
            var activeContainer = _container;
            return new SharedSqlServerContainerLease(
                activeContainer.GetConnectionString(),
                () => ReleaseAsync(activeContainer));
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task ReleaseAsync(MsSqlContainer container)
    {
        await Gate.WaitAsync();
        try
        {
            if (!ReferenceEquals(_container, container))
                return;

            _leaseCount--;
            if (_leaseCount != 0)
                return;

            _container = null;
            _image = null;
            await container.DisposeAsync();
        }
        finally
        {
            Gate.Release();
        }
    }
}

internal sealed class SharedSqlServerContainerLease(
    string connectionString,
    Func<Task> release) : IAsyncDisposable
{
    private Func<Task>? _release = release;

    internal string ConnectionString { get; } = connectionString;

    public ValueTask DisposeAsync()
    {
        var release = Interlocked.Exchange(ref _release, null);
        return release is null ? ValueTask.CompletedTask : new ValueTask(release());
    }
}
