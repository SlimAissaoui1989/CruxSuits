using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

public sealed class PersonsIntegrationFixture : IAsyncLifetime
{
    private readonly Dictionary<string, string?> _originalEnvironmentValues = new();

    internal PersonsApiFactory Factory { get; private set; } = null!;
    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        SetTestEnvironmentVariable("Jwt__Authority", "https://identity.test.local");
        SetTestEnvironmentVariable("Jwt__Audience", "cruxsuits-persons-integration-tests");
        Factory = new PersonsApiFactory();
        Client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();
        if (Factory is not null)
            await Factory.DisposeAsync();

        foreach (var (name, value) in _originalEnvironmentValues)
            Environment.SetEnvironmentVariable(name, value);
    }

    private void SetTestEnvironmentVariable(string name, string value)
    {
        _originalEnvironmentValues[name] = Environment.GetEnvironmentVariable(name);
        Environment.SetEnvironmentVariable(name, value);
    }
}
