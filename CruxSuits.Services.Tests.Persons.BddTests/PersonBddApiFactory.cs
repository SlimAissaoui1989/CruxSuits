
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Tests;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CruxSuits.Services.Persons.Tests.BddTests;

internal sealed class PersonBddApiFactory : WebApplicationFactory<PersonContext>
{
    internal string DatabaseName { get; } = $"ReferenceDataBddTests_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureLogging(logging => logging.ClearProviders());
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Authority"] = "https://identity.test.local",
                ["Jwt:Audience"] = "cruxsuits-reference-data-bdd-tests"
            });
        });
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<PersonContext>>();
            services.RemoveAll<PersonContext>();
            services.AddDbContext<PersonContext>((serviceProvider, options) =>
            {
                var configuration = serviceProvider.GetRequiredService<IConfiguration>();
                var testConnectionString = PersonsTestDatabase.GetConnectionString(configuration, DatabaseName);
                options.UseSqlServer(testConnectionString, sqlOptions => sqlOptions.UseCompatibilityLevel(120));
            });

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = BddTestAuthenticationHandler.SchemeName;
                    options.DefaultChallengeScheme = BddTestAuthenticationHandler.SchemeName;
                    options.DefaultScheme = BddTestAuthenticationHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, BddTestAuthenticationHandler>(
                    BddTestAuthenticationHandler.SchemeName,
                    _ => { });
        });
    }
}
