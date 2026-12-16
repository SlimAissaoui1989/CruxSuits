using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using CruxSuits.Tests.Shared.EntityFramework;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CruxSuits.Services.Files.Infrastructure.Storage;

namespace CruxSuits.Services.Files.Tests.IntegrationTests;

internal sealed class FilesApiFactory(
    IFileStorageWriter? fileStorageWriter = null,
    ISaveChangesInterceptor? saveChangesInterceptor = null)
    : TestApiFactory<FilesContext>(null, "files", "integration")
{
    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.ConfigureDbContext<FilesContext>(options =>
            {
                options.UseSchemaOnlyMigrations();
                if (saveChangesInterceptor is not null)
                    options.AddInterceptors(saveChangesInterceptor);
            });

            if (fileStorageWriter is not null)
            {
                services.RemoveAll<IFileStorageWriter>();
                services.AddSingleton<IFileStorageWriter>(fileStorageWriter);
            }
        });
    }

    public override Task InitializeServicesAsync(IServiceProvider services, CancellationToken cancellationToken = default) =>
        services.GetRequiredService<FilesContext>().Database.MigrateAsync(cancellationToken);
}
