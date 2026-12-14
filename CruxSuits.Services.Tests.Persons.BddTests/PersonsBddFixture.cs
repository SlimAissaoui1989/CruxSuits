using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;

namespace CruxSuits.Services.Persons.Tests.BddTests;

public sealed class PersonsBddFixture : TestApiFixture<PersonContext>
{
    public PersonsBddFixture()
        : base("persons", "bdd", databaseProvider: null, localConnectionString: null, factory: new PersonsBddApiFactory())
    {
    }

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        EnvironmentVariables["Localization__DefaultLanguageId"] = "en";
        return Task.CompletedTask;
    }
}
