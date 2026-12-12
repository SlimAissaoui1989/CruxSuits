using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared.EntityFramework;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests;

public sealed class PersonsBddFixture()
    : DbContextApiFixture<PersonContext>(new NaturalPersonBddApiFactory()), IAsyncLifetime
{
    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());
}
