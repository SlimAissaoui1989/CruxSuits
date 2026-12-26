using CruxIT.Library.API;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.ReferenceDatas.Workers;
using CruxSuits.Services.ReferenceDatas.Cache.Language;
using CruxSuits.Services.ReferenceDatas.Cache.CountryName;
using CruxSuits.Services.ReferenceDatas.Profiles;
using CruxSuits.Services.ReferenceDatas.Services;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;
using CruxSuits.Services.Shared.Catalogs;
using CruxSuits.Services.Shared.Messaging;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Services.Shared.ServiceDefaults;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args)
    .AddCruxSuitsServiceDefaults(serviceScope: "reference-data.api");

builder.Services.AddCruxSuitsCatalogCache(builder.Configuration, builder.Environment);
if (!string.IsNullOrWhiteSpace(builder.Configuration["RabbitMq:ConnectionUri"]))
{
    builder.Services.AddCruxSuitsRabbitMq(builder.Configuration);
    builder.Services.AddHostedService<OutboxMessageWorker>();
}

builder.Services.AddDbContext<ReferenceDataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Repositories
builder.Services.AddScoped<IAdministrativeAreaRepository, AdministrativeAreaRepository>();
builder.Services.AddScoped<IAdministrativeAreaNameRepository, AdministrativeAreaNameRepository>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryNameRepository, CountryNameRepository>();
builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddScoped<ICurrencyNameRepository, CurrencyNameRepository>();
builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<ILocalityRepository, LocalityRepository>();
builder.Services.AddScoped<ILocalityNameRepository, LocalityNameRepository>();
builder.Services.AddScoped<IOutboxMessageRepository, OutboxMessageRepository>();
builder.Services.AddScoped<IReferenceDataUnitOfWork, ReferenceDataUnitOfWork>();

//Services
builder.Services.AddScoped<IAdministrativeAreaService, AdministrativeAreaService>();
builder.Services.AddScoped<IAdministrativeAreaNameService, AdministrativeAreaNameService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICountryNameService, CountryNameService>();
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<ICurrencyNameService, CurrencyNameService>();
builder.Services.AddScoped<ILanguageService, LanguageService>();
builder.Services.AddScoped<ILocalityService, LocalityService>();
builder.Services.AddScoped<ILocalityNameService, LocalityNameService>();

builder.Services.AddSingleton<LanguageCatalogOwner>(provider => new LanguageCatalogOwner(
    provider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(),
    provider.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>(),
    LanguageCatalogCacheOptions.RedisLanguageKey,
    LanguageCatalogCacheOptions.LocalCacheTtl,
    LanguageCatalogCacheOptions.RedisCacheTtl,
    provider.GetRequiredService<ILogger<LanguageCatalogOwner>>(),
    provider.GetRequiredService<IServiceScopeFactory>(),
    provider.GetService<CruxSuits.Services.Shared.Messaging.INotificationPublisher>(),
    provider.GetService<CatalogNotificationWorker>()));
builder.Services.AddSingleton<ILanguageCatalogOwner>(provider => provider.GetRequiredService<LanguageCatalogOwner>());
builder.Services.AddSingleton<ICatalogCache<LanguageResponse>>(provider => provider.GetRequiredService<LanguageCatalogOwner>());
builder.Services.AddSingleton<CountryNameCatalogOwner>(provider => new CountryNameCatalogOwner(
    provider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>(),
    provider.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>(),
    CountryNameCatalogCacheOptions.RedisCountryNameKey,
    CountryNameCatalogCacheOptions.LocalCacheTtl,
    CountryNameCatalogCacheOptions.RedisCacheTtl,
    provider.GetRequiredService<ILogger<CountryNameCatalogOwner>>(),
    provider.GetRequiredService<IServiceScopeFactory>(),
    provider.GetService<CruxSuits.Services.Shared.Messaging.INotificationPublisher>(),
    provider.GetService<CatalogNotificationWorker>()));
builder.Services.AddSingleton<ICountryNameCatalogOwner>(provider => provider.GetRequiredService<CountryNameCatalogOwner>());
builder.Services.AddSingleton<ICatalogCache<CountryNameResponse>>(provider => provider.GetRequiredService<CountryNameCatalogOwner>());
builder.Services.AddSingleton<ILanguageCatalogCache, LanguageCatalogCache>();
builder.Services.AddSingleton<ICountryNameCatalogCache, CountryNameCatalogCache>();
builder.Services.AddSingleton<IIdentityClient, IdentityClient>();
builder.Services.AddHttpClient(IdentityClient.TokenClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    });
builder.Services.AddHttpClient(LanguageCatalogCache.EndpointClientName, (services, client) =>
    client.BaseAddress = services.GetRequiredService<IConfiguration>().GetBaseAddress("ReferenceDatas:BaseUrl"))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    });
builder.Services.AddHttpClient(CountryNameCatalogCache.EndpointClientName, (services, client) =>
    client.BaseAddress = services.GetRequiredService<IConfiguration>().GetBaseAddress("ReferenceDatas:BaseUrl"))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    });
builder.Services.AddScoped<ILanguageRequestResolver, LanguageRequestResolver>();

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AdministrativeAreaProfile>();
    cfg.AddProfile<AdministrativeAreaNameProfile>();
    cfg.AddProfile<CountryProfile>();
    cfg.AddProfile<CountryNameProfile>();
    cfg.AddProfile<CurrencyProfile>();
    cfg.AddProfile<CurrencyNameProfile>();
    cfg.AddProfile<LanguageProfile>();
    cfg.AddProfile<LocalityProfile>();
    cfg.AddProfile<LocalityNameProfile>();
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCruxSuitsServiceDefaults();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.LogOnRequest();
app.LogOnExceptionHandler();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
