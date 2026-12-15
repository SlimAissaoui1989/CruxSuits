using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Localization;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using CruxSuits.Tests.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

internal sealed class PersonsApiFactory() : TestApiFactory<PersonContext>(null, "persons", "integration")
{
    private readonly string _databaseName = $"NaturalPersonsIntegrationTests_{Guid.NewGuid():N}";

    protected override void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = "persons-integration-test";
    }

    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<PersonContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<PersonContext>>();
            services.RemoveAll<PersonContext>();

            AddMockedReferenceDatasClient(services);

            services.AddDbContext<PersonContext>((_, options) => options.UseInMemoryDatabase(_databaseName));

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
