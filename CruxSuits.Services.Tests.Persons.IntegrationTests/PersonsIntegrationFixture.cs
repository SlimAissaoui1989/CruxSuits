using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared.EntityFramework;
using Xunit;

[assembly: AssemblyFixture(typeof(CruxSuits.Services.Persons.Tests.IntegrationTests.PersonsIntegrationFixture))]

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

public sealed class PersonsIntegrationFixture()
    : DbContextApiFixture<PersonContext>(new PersonsApiFactory()), IAsyncLifetime
{
    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());

    public static readonly Guid SeededNaturalPersonId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid SeededOrganisationId = Guid.Parse("20000000-0000-0000-0000-000000000001");

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await base.AfterInitializeAsync(cancellationToken);

        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        context.AddRange(
            new NaturalPerson
            {
                Id = SeededNaturalPersonId,
                FirstName = "Alice",
                LastName = "Martin",
                DisplayName = "Alice Martin",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Organisation
            {
                Id = SeededOrganisationId,
                DisplayName = "Northwind Group",
                AlternateName = "Northwind",
                OrganisationTypeId = 1,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            });
        await context.SaveChangesAsync(cancellationToken);
    }
}
