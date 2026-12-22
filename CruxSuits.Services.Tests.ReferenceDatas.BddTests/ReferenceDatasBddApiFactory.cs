using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests;

internal sealed class ReferenceDatasBddApiFactory()
    : TestApiFactory<ReferenceDataContext>(null, "reference-data", "bdd")
{
    protected override void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = "reference-data-bdd-test";
        options.ServiceScope = "reference-data.api";
    }

    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.ConfigureDbContext<ReferenceDataContext>(option => option.UseSchemaOnlyMigrations());

            var languageCatalog = new Mock<ILanguageCatalogCache>();
            languageCatalog
                .Setup(cache => cache.GetAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new[]
                {
                    new LanguageResponse { Id = "en", EnglishName = "English", NativeName = "English" },
                    new LanguageResponse { Id = "ar", EnglishName = "Arabic", NativeName = "العربية", IsRightToLeft = true },
                    new LanguageResponse { Id = "fr", EnglishName = "French", NativeName = "Français" }
                });

            services.RemoveAll<ILanguageCatalogCache>();
            services.AddSingleton(languageCatalog.Object);
            services.RemoveAll<IDistributedCache>();
            services.AddDistributedMemoryCache();
            services.RemoveAll<INotificationPublisher>();
        });
    }

    public override Task InitializeServicesAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default) =>
        services.GetRequiredService<ReferenceDataContext>().Database.MigrateAsync(cancellationToken);
}
