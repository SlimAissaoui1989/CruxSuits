using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests;

internal sealed class CountriesBddApiFactory() : TestApiFactory<ReferenceDataContext>(null, "reference-data", "bdd")
{
    internal string DatabaseName { get; } = $"ReferenceDataBddTests_{Guid.NewGuid():N}";

    protected override void ConfigureAuthentication(TestAuthenticationOptions options)
    {
        options.UserName = "reference-data-bdd-test";
        options.ServiceScope = "reference-data.api";
    }

    protected override void AfterConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ReferenceDataContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<ReferenceDataContext>>();
            services.RemoveAll<ReferenceDataContext>();
            services.AddDbContext<ReferenceDataContext>((serviceProvider, options) =>
            {
                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                var testConnectionString = ReferenceDatasTestDatabase.GetConnectionString(configuration, DatabaseName);
                options.UseSqlServer(testConnectionString, sqlOptions => sqlOptions.UseCompatibilityLevel(120));
            });

        });
    }
}
