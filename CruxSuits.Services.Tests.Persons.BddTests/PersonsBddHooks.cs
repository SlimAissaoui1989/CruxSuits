using CruxSuits.Services.Persons.Tests.BddTests;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests;

[Binding]
public static class PersonsBddHooks
{
    [AfterTestRun]
    public static Task StopSharedApi() => PersonsBddFixture.DisposeSharedAsync();
}
