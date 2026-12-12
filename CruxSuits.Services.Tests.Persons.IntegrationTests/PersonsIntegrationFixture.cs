using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared.EntityFramework;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

public sealed class PersonsIntegrationFixture()
    : DbContextApiFixture<PersonContext>(new PersonsApiFactory()), IAsyncLifetime
{
    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());
}
