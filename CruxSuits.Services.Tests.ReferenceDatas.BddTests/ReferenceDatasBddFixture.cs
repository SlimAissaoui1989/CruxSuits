using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared.EntityFramework;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests;

public sealed class ReferenceDatasBddFixture()
    : DbContextApiFixture<ReferenceDataContext>(new CountriesBddApiFactory()), IAsyncLifetime
{
    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());
}
