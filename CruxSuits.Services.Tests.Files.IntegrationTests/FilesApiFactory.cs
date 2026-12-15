using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Files.Tests.IntegrationTests;

internal sealed class FilesApiFactory() : TestApiFactory<FilesContext>(null, "files", "integration")
{
    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
            services.ConfigureDbContext<FilesContext>(options => options.UseSchemaOnlyMigrations()));
    }

    public override Task InitializeServicesAsync(IServiceProvider services, CancellationToken cancellationToken = default) =>
        services.GetRequiredService<FilesContext>().Database.MigrateAsync(cancellationToken);
}
