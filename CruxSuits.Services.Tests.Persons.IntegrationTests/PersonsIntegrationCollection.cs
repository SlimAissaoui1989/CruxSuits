using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class PersonsIntegrationCollection : ICollectionFixture<PersonsIntegrationFixture>
{
    public const string Name = "Persons integration";
}
