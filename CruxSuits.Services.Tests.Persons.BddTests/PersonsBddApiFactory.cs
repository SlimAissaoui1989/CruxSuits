using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.Persons.Tests.BddTests;

internal sealed class PersonsBddApiFactory() : TestApiFactory<PersonContext>(null, "persons", "bdd")
{
    private readonly IReadOnlyList<LanguageResponse> _languageResponses = new[]
    {
        new LanguageResponse { Id = "en", EnglishName = "English", NativeName = "English" },
        new LanguageResponse { Id = "ar", EnglishName = "Arabic", NativeName = "العربية", IsRightToLeft = true },
        new LanguageResponse { Id = "fr", EnglishName = "French", NativeName = "Français" }
    };

    protected override void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = "persons-bdd-test";
        options.ServiceScope = "persons.api";
    }

    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureTestServices(services =>
        {

            services.ConfigureDbContext<PersonContext>(option => option.UseSchemaOnlyMigrations());
            services.RemoveAll<IReferenceDatasClient>();
            services.AddSingleton(CreateReferenceDatasClientMock().Object);

            var languageCatalog = new Mock<ILanguageCatalogCache>();
            languageCatalog.Setup(cache => cache.GetAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(_languageResponses);
            services.RemoveAll<ILanguageCatalogCache>();
            services.AddSingleton(languageCatalog.Object);
        });
    }

    public override async Task InitializeServicesAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await services.GetRequiredService<PersonContext>().Database.MigrateAsync(cancellationToken);
    }

    private Mock<IReferenceDatasClient> CreateReferenceDatasClientMock()
    {
        var client = new Mock<IReferenceDatasClient>();
        client.Setup(value => value.GetLanguagesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_languageResponses);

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
