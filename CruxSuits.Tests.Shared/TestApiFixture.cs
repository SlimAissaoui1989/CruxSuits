using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Tests.Shared;

public class TestApiFixture<TEntryPoint>
    where TEntryPoint : class
{
    private const string DefaultConnectionStringEnvironmentKey = "ConnectionStrings__DefaultConnection";

    private readonly TestApiFactory<TEntryPoint> _apiFactory;
    private readonly string? _databaseProvider;
    private readonly string? _localConnectionString;
    private SharedSqlServerContainerLease? _containerLease;
    private string? _serverConnectionString;
    private TestApiFactory<TEntryPoint>? _factory;
    private HttpClient? _client;
    private bool _disposed;

    public TestApiFixture(
        TestApiFactory<TEntryPoint> factory)
    {
        _apiFactory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public TestApiFixture(
        string serviceName,
        string testSuiteName,
        string? databaseProvider,
        string? localConnectionString,
        TestApiFactory<TEntryPoint> factory)
    {
        _apiFactory = factory ?? throw new ArgumentNullException(nameof(factory));

        ValidateDatabaseNamePart(serviceName, nameof(serviceName));
        ValidateDatabaseNamePart(testSuiteName, nameof(testSuiteName));
        DatabaseName = $"{serviceName}_{testSuiteName}_{Guid.NewGuid():N}";
        if (DatabaseName.Length > 128)
            throw new ArgumentException("The generated SQL Server database name must fit within 128 characters.");

        _databaseProvider = databaseProvider;
        _localConnectionString = localConnectionString;
    }

    public string? DatabaseName { get; }
    public string? ConnectionString { get; private set; }

    public TestApiFactory<TEntryPoint> Factory =>
        _factory ?? throw new InvalidOperationException("Initialize the test API fixture before accessing its factory.");

    public HttpClient Client =>
        _client ?? throw new InvalidOperationException("Initialize the test API fixture before accessing its client.");

    protected virtual Dictionary<string, string?> EnvironmentVariables { get; set; } = new();

    protected virtual Task BeforeDatabaseInitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual Task AfterDatabaseInitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual string? GetDatabaseProvider() =>
        _databaseProvider ?? Environment.GetEnvironmentVariable("TEST_DATABASE_PROVIDER");

    protected virtual string? GetLocalDatabaseConnectionString() =>
        _localConnectionString ?? Environment.GetEnvironmentVariable("TEST_DATABASE_CONNECTION_STRING");

    protected virtual string GetSqlServerImage() => "mcr.microsoft.com/mssql/server:2022-latest";

    protected virtual string? GetJwtAuthority() =>
        _apiFactory.JwtAuthority;

    protected virtual string? GetJwtAudience() =>
        _apiFactory.JwtAudience;

    protected virtual string? GetDefaultLanguageId() => null;

    protected virtual Task BeforeInitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual Task AfterInitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    protected virtual void ConfigureClient(HttpClient client)
    {
        client.DefaultRequestHeaders.Add("current_language", "en");
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
    }

    public Task InitializeAsync() => InitializeAsync(CancellationToken.None);

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_client is not null)
            throw new InvalidOperationException("The test API fixture is already initialized.");

        cancellationToken.ThrowIfCancellationRequested();
        await BeforeInitializeAsync(cancellationToken);

        if (_factory is null)
        {
            var connectionString = DatabaseName is null ? null : await InitializeDatabaseAsync(cancellationToken);
            _factory = await _apiFactory.CreateFactoryAsync(connectionString, cancellationToken);
        }

        var client = CreateClientWithTestEnvironment(Factory);

        try
        {
            ConfigureClient(client);
            await using var scope = Factory.Services.CreateAsyncScope();
            await Factory.InitializeServicesAsync(scope.ServiceProvider, cancellationToken);

            _client = client;
            await AfterInitializeAsync(cancellationToken);
        }
        catch
        {
            _client = null;
            client.Dispose();
            throw;
        }
    }

    private async Task DisposeDatabaseAsync()
    {
        try
        {
            if (ConnectionString is { } connectionString)
            {
                using var databaseConnection = new SqlConnection(connectionString);
                SqlConnection.ClearPool(databaseConnection);
                await DropDatabaseAsync();
            }
        }
        finally
        {
            if (_containerLease is not null)
            {
                await _containerLease.DisposeAsync();
                _containerLease = null;
            }
        }
    }

    public virtual async Task DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        _client?.Dispose();
        _client = null;
        try
        {
            await (_factory ?? _apiFactory).DisposeAsync();
        }
        finally
        {
            try
            {
                if (_factory is not null && !ReferenceEquals(_factory, _apiFactory))
                    await _apiFactory.DisposeAsync();
            }
            finally
            {
                await DisposeDatabaseAsync();
            }
        }
    }

    public HttpClient CreateClientWithTestEnvironment(WebApplicationFactory<TEntryPoint> factory)
    {
        // Environment variables are process-wide, including across different fixture types.
        lock (TestApiEnvironment.StartupLock)
        {
            var settings = BuildEnvironmentSettings();
            var originalValues = new Dictionary<string, string?>();
            try
            {
                foreach (var (name, value) in settings)
                {
                    if (value is null)
                        continue;

                    originalValues[name] = Environment.GetEnvironmentVariable(name);
                    Environment.SetEnvironmentVariable(name, value);
                }

                return factory.CreateClient(new WebApplicationFactoryClientOptions
                {
                    BaseAddress = new Uri("https://localhost")
                });
            }
            finally
            {
                foreach (var (name, value) in originalValues)
                    Environment.SetEnvironmentVariable(name, value);
            }
        }
    }

    private Dictionary<string, string?> BuildEnvironmentSettings()
    {
        var settings = new Dictionary<string, string?>(EnvironmentVariables, EnvironmentVariables.Comparer);

        if (ConnectionString is { } connectionString)
            settings[DefaultConnectionStringEnvironmentKey] = connectionString;

        settings.TryAdd("Jwt__Authority", GetJwtAuthority());
        settings.TryAdd("Jwt__Audience", GetJwtAudience());
        settings.TryAdd("Localization__DefaultLanguageId", GetDefaultLanguageId());
        return settings;
    }

    private async Task<string> InitializeDatabaseAsync(CancellationToken cancellationToken)
    {
        if (ConnectionString is { } existingConnectionString)
            return existingConnectionString;

        await BeforeDatabaseInitializeAsync(cancellationToken);
        var databaseProvider = GetDatabaseProvider();
        if (string.Equals(databaseProvider, "Docker", StringComparison.OrdinalIgnoreCase))
        {
            _containerLease = await SharedSqlServerContainer.AcquireAsync(GetSqlServerImage(), cancellationToken);
            _serverConnectionString = _containerLease.ConnectionString;
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(databaseProvider)
                && !string.Equals(databaseProvider, "Local", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Select Local or Docker for the test database provider.");

            _serverConnectionString = GetLocalDatabaseConnectionString();
            if (string.IsNullOrWhiteSpace(_serverConnectionString))
                throw new InvalidOperationException("Set TEST_DATABASE_CONNECTION_STRING or supply a local SQL Server connection string.");
        }

        try
        {
            await ExecuteOnMasterAsync($"CREATE DATABASE [{DatabaseName}]", cancellationToken);
            var connectionString = CreateConnectionString(DatabaseName!);
            ConnectionString = connectionString;
            await AfterDatabaseInitializeAsync(cancellationToken);
            return connectionString;
        }
        catch
        {
            if (_containerLease is not null)
            {
                if (ConnectionString is not null)
                {
                    try
                    {
                        await DropDatabaseAsync();
                    }
                    catch
                    {
                        // Preserve the initialization failure; the shared container remains available to other fixtures.
                    }

                    ConnectionString = null;
                }

                await _containerLease.DisposeAsync();
                _containerLease = null;
            }

            throw;
        }
    }

    private string CreateConnectionString(string databaseName) =>
        new SqlConnectionStringBuilder(_serverConnectionString) { InitialCatalog = databaseName }.ConnectionString;

    private static void ValidateDatabaseNamePart(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (value.Any(character => !char.IsAsciiLetterOrDigit(character) && character != '-' && character != '_'))
            throw new ArgumentException("Use only ASCII letters, digits, hyphens, or underscores.", parameterName);
    }

    private async Task ExecuteOnMasterAsync(string sql, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(CreateConnectionString("master"));
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private Task DropDatabaseAsync() => ExecuteOnMasterAsync(
        $"ALTER DATABASE [{DatabaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{DatabaseName}]",
        CancellationToken.None);
}

internal static class TestApiEnvironment
{
    internal static object StartupLock { get; } = new();
}
