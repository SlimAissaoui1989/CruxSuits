using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Persons.Tests.BddTests;

public sealed class PersonsBddFixture(bool seedAddressTypes = true)
    : TestApiFixture<PersonContext>("persons", "bdd", databaseProvider: null, localConnectionString: null, factory: new PersonsBddApiFactory())
{
    private readonly bool _seedAddressTypes = seedAddressTypes;

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        EnvironmentVariables["Localization__DefaultLanguageId"] = "en";
        return Task.CompletedTask;
    }

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();

        if (!_seedAddressTypes)
        {
            context.Add(new OrganisationType { CreatedDate = DateTime.UtcNow, IsDeleted = false });
            await context.SaveChangesAsync(cancellationToken);
            return;
        }

        context.AddRange(
            new OrganisationType { CreatedDate = DateTime.UtcNow, IsDeleted = false },
            new AddressType { IsOrganisationAddressType = false, IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false },
            new AddressType { IsOrganisationAddressType = true, IsNaturalPersonAddressType = false, CreatedDate = DateTime.UtcNow, IsDeleted = false },
            new AddressType { IsOrganisationAddressType = true, IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);

        // The first natural person address type must have ID 4, as expected by the scenarios.
        context.Add(new AddressType { IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);
    }
}
