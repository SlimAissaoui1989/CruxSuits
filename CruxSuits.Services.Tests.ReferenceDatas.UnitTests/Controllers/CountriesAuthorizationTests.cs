using System.Reflection;
using CruxSuits.Services.ReferenceDatas.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace CruxSuits.Services.Tests.UnitTests.Controllers;

public sealed class CountriesAuthorizationTests
{
    // Contract check: verifies each country action keeps its intended authorization declaration;
    // A pass confirms only phone code options are anonymous and Exists keeps the service policy;
    // Failure means a country endpoint could become exposed or require the wrong identity.
    [Fact]
    public void Actions_KeepExpectedAuthorizationContract()
    {
        var controllerType = typeof(CountriesController);
        Assert.Single(controllerType.GetCustomAttributes<AuthorizeAttribute>());

        var actions = controllerType
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any())
            .ToArray();

        Assert.Equal(7, actions.Length);

        foreach (var action in actions)
        {
            var isAnonymous = action.GetCustomAttributes<AllowAnonymousAttribute>().Any();
            Assert.Equal(action.Name == nameof(CountriesController.GetPhoneCodeOptions), isAnonymous);

            var policies = action.GetCustomAttributes<AuthorizeAttribute>().ToArray();
            if (action.Name == nameof(CountriesController.Exists))
            {
                Assert.Equal("ServiceToService", Assert.Single(policies).Policy);
            }
            else
            {
                Assert.Empty(policies);
            }
        }
    }
}
