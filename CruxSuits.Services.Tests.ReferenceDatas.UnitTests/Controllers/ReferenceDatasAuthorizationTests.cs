using System.Reflection;
using CruxSuits.Services.ReferenceDatas.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace CruxSuits.Services.Tests.UnitTests.Controllers;

public sealed class ReferenceDatasAuthorizationTests
{
    // Contract check: verifies all ReferenceDatas controllers protect actions and keep service-only policies;
    // A pass confirms only the explicitly listed actions are anonymous or service restricted;
    // Failure means a controller endpoint could gain unintended access.
    [Fact]
    public void Controllers_KeepExpectedAuthorizationContract()
    {
        var serviceOnlyActions = new HashSet<(Type Controller, string Action)>
        {
            (typeof(AdministrativeAreasController), nameof(AdministrativeAreasController.Exists)),
            (typeof(AdministrativeAreaNamesController), nameof(AdministrativeAreaNamesController.GetNameValue)),
            (typeof(CountriesController), nameof(CountriesController.Exists)),
            (typeof(CountryNamesController), nameof(CountryNamesController.GetNameValue)),
            (typeof(CountryNamesController), nameof(CountryNamesController.GetCatalog)),
            (typeof(LocalitiesController), nameof(LocalitiesController.Exists)),
            (typeof(LocalityNamesController), nameof(LocalityNamesController.GetNameValue))
        };
        var controllers = new[]
        {
            typeof(AdministrativeAreasController),
            typeof(AdministrativeAreaNamesController),
            typeof(CountriesController),
            typeof(CountryNamesController),
            typeof(CurrenciesController),
            typeof(CurrencyNamesController),
            typeof(LanguagesController),
            typeof(LocalitiesController),
            typeof(LocalityNamesController)
        };

        foreach (var controller in controllers)
        {
            Assert.Single(controller.GetCustomAttributes<AuthorizeAttribute>());
            var actions = controller
                .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(method => method.GetCustomAttributes<HttpMethodAttribute>().Any())
                .ToArray();
            Assert.NotEmpty(actions);

            foreach (var action in actions)
            {
                var allowAnonymous = action.GetCustomAttributes<AllowAnonymousAttribute>().Any();
                Assert.Equal(controller == typeof(CountriesController)
                    && action.Name == nameof(CountriesController.GetPhoneCodeOptions), allowAnonymous);

                var policies = action.GetCustomAttributes<AuthorizeAttribute>().ToArray();
                if (serviceOnlyActions.Contains((controller, action.Name)))
                    Assert.Equal("ServiceToService", Assert.Single(policies).Policy);
                else
                    Assert.Empty(policies);
            }
        }
    }
}

