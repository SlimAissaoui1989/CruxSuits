using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

internal sealed class PersonsApiFactory : WebApplicationFactory<PersonContext>
{
    private readonly string _databaseName = $"NaturalPersonsIntegrationTests_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Authority"] = "https://identity.test.local",
                ["Jwt:Audience"] = "cruxsuits-persons-integration-tests"
            });
        });
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<PersonContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<PersonContext>>();
            services.RemoveAll<PersonContext>();

            AddMockedReferenceDatasClient(services);

            services.AddDbContext<PersonContext>((_, options) => options.UseInMemoryDatabase(_databaseName));

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = IntegrationTestAuthenticationHandler.SchemeName;
                    options.DefaultChallengeScheme = IntegrationTestAuthenticationHandler.SchemeName;
                    options.DefaultScheme = IntegrationTestAuthenticationHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, IntegrationTestAuthenticationHandler>(
                    IntegrationTestAuthenticationHandler.SchemeName,
                    _ => { });
        });
    }

    private void AddMockedReferenceDatasClient(IServiceCollection services)
    {
        Mock<IReferenceDatasClient> referenceDatasClient = new();
        referenceDatasClient.Setup(client => client.CountryExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        referenceDatasClient.Setup(client => client.LocalityExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        referenceDatasClient.Setup(client => client.GetLocalityNameAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string localityId, string languageId, CancellationToken _) =>
                (localityId, languageId) switch
                {
                    ("TN-TU-BRD", "en" or "fr") => "Le Bardo",
                    ("TN-TU-BRD", "ar") => "باردو",
                    _ => null
                });

        services.RemoveAll<IReferenceDatasClient>();
        services.AddSingleton<IReferenceDatasClient>(referenceDatasClient.Object);
    }
}
