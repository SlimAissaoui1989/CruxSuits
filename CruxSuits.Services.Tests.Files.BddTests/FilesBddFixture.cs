using CruxSuits.Services.Files.Tests.IntegrationTests;
using Xunit;

namespace CruxSuits.Services.Tests.Files.BddTests;

public sealed class FilesBddFixture : IAsyncLifetime
{
    private readonly FilesServiceIntegrationFixture _integrationFixture = new();

    public HttpClient Client => _integrationFixture.Client;

    public Task InitializeAsync() => _integrationFixture.InitializeAsync();

    public Task DisposeAsync() => _integrationFixture.DisposeAsync();
}
