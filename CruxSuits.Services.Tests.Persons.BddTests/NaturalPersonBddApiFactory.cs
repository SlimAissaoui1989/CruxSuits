
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Tests.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.Persons.Tests.BddTests;

internal sealed class NaturalPersonBddApiFactory() : TestApiFactory<PersonContext>(null, "person", "bdd")
{
    internal string DatabaseName { get; } = $"PersonBddTests_{Guid.NewGuid():N}";

    protected override void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = "person-bdd-test";
        options.ServiceScope = "person.api";
    }

    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IReferenceDatasClient>();
            services.AddSingleton(CreateReferenceDatasClientMock().Object);

            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<PersonContext>>();
            services.RemoveAll<PersonContext>();
            services.AddDbContext<PersonContext>((serviceProvider, options) =>
            {
                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                var testConnectionString = PersonsTestDatabase.GetConnectionString(configuration, DatabaseName);
                options.UseSqlServer(testConnectionString, sqlOptions => sqlOptions.UseCompatibilityLevel(120));
            });

        });
    }

    private static Mock<IReferenceDatasClient> CreateReferenceDatasClientMock()
    {
        var client = new Mock<IReferenceDatasClient>();
        client.Setup(value => value.CountryExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string countryId, CancellationToken _) => countryId == "TN");

        client.Setup(value => value.LocalityExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string localityId, CancellationToken _) => localityId == "TN-TU-BRD");

        client.Setup(value => value.GetLocalityNameAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string localityId, string languageId, CancellationToken _) => (localityId, languageId) switch
            {
                ("TN-TU-BRD", "en" or "fr") => "Le Bardo",
                ("TN-TU-BRD", "ar") => "باردو",
                _ => null
            });

        return client;
    }
}
