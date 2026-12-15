using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Tests.Shared;

public class TestApiFactory<TEntryPoint>
    : WebApplicationFactory<TEntryPoint> where TEntryPoint : class
{
    private string? _databaseConnectionString;
    private readonly string _serviceName;
    private readonly string _testSuiteName;

    public TestApiFactory(string? databaseConnectionString, string serviceName, string testSuiteName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);
        ArgumentException.ThrowIfNullOrWhiteSpace(testSuiteName);

        _databaseConnectionString = databaseConnectionString;
        _serviceName = serviceName;
        _testSuiteName = testSuiteName;
    }

    internal string JwtAuthority => $"https://{_serviceName}.test.local";
    internal string JwtAudience => $"cruxsuits-{_serviceName}-{_testSuiteName}-tests";

    public virtual Task<TestApiFactory<TEntryPoint>> CreateFactoryAsync(
        string? databaseConnectionString, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (databaseConnectionString is not null)
            _databaseConnectionString = databaseConnectionString;

        return Task.FromResult(this);
    }

    public virtual Task InitializeServicesAsync(
        IServiceProvider services, CancellationToken cancellationToken = default) => Task.CompletedTask;

    protected virtual void BeforeConfigureWebHost(IWebHostBuilder builder)
    { }


    protected virtual void AfterConfigureWebHost(IWebHostBuilder builder)
    { }

    protected virtual void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = $"{_testSuiteName}-test-user";
        options.ServiceScope = $"{_serviceName}.api";
        options.IncludeFileIdentityClaims = _serviceName == "files";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        BeforeConfigureWebHost(builder);
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            var settings = new Dictionary<string, string?>
            {
                ["Jwt:Authority"] = JwtAuthority,
                ["Jwt:Audience"] = JwtAudience
            };
            if (_databaseConnectionString is not null)
                settings["ConnectionStrings:DefaultConnection"] = _databaseConnectionString;

            configuration.AddInMemoryCollection(settings);
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultScheme = TestAuthenticationHandler.SchemeName;
            })
                .AddScheme<TestAuthenticationOptions, TestAuthenticationHandler>(
                    TestAuthenticationHandler.SchemeName,
                    ConfigureAuthentication);
        });
        AfterConfigureWebHost(builder);
    }
}
