using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.Shared.Localization;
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
using Microsoft.Extensions.Logging;
using Moq;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests;

internal sealed class ReferenceDatasApiFactory() : TestApiFactory<ReferenceDataContext>(null, "reference-data", "integration")
{
    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
            services.ConfigureDbContext<ReferenceDataContext>(option => option.UseSchemaOnlyMigrations())
        );
    }

    public override async Task InitializeServicesAsync(IServiceProvider services, CancellationToken cancellationToken = default)
        => await services.GetRequiredService<ReferenceDataContext>().Database.MigrateAsync();

}
