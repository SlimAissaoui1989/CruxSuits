using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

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
            services.ConfigureDbContext<ReferenceDataContext>(option => option.UseSchemaOnlyMigrations())
        );
    }

    public override Task InitializeServicesAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default) =>
        services.GetRequiredService<ReferenceDataContext>().Database.MigrateAsync(cancellationToken);
}
