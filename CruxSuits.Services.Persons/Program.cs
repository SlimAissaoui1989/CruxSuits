using CruxSuits.Services.Shared.Catalogs;
using CruxIT.Library.API;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Profiles;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.ServiceDefaults;
using Microsoft.EntityFrameworkCore;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.CountryName;
using CruxSuits.Services.Shared.Messaging;

var builder = WebApplication.CreateBuilder(args);
builder.AddCruxSuitsServiceDefaults(serviceScope: "persons.api");
builder.Services.AddCruxSuitsCatalogCache(builder.Configuration, builder.Environment);
builder.Services.AddSingleton<ILanguageCatalogCache, LanguageCatalogCache>();
builder.Services.AddSingleton<ICountryNameCatalogCache, CountryNameCatalogCache>();
builder.Services.AddSingleton<IIdentityClient, IdentityClient>();
builder.Services.AddHttpClient(IdentityClient.TokenClientName)
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false
    });
builder.Services.AddScoped<ILanguageRequestResolver, LanguageRequestResolver>();
builder.Services.AddCruxSuitsRabbitMqConsumer(builder.Configuration, "persons", LanguageCatalogChanged.ExchangeName,
    async (provider, cancellationToken) =>
    {
        var cache = provider.GetRequiredService<ILanguageCatalogCache>();
        if (cache.TryGetFromMemory(out _))
            await cache.ReadFromRedisAsync(cancellationToken);
    });

builder.Services.AddDbContext<PersonContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IAddressRepository, AddressRepository>();
builder.Services.AddScoped<IAddressTypeRepository, AddressTypeRepository>();
builder.Services.AddScoped<IAddressTypeNameRepository, AddressTypeNameRepository>();
builder.Services.AddScoped<IOrganisationRepository, OrganisationRepository>();
builder.Services.AddScoped<IOrganisationTypeRepository, OrganisationTypeRepository>();
builder.Services.AddScoped<IOrganisationTypeNameRepository, OrganisationTypeNameRepository>();
builder.Services.AddScoped<IOrganisationContactRepository, OrganisationContactRepository>();
builder.Services.AddScoped<IOrganisationLegalIdentityRepository, OrganisationLegalIdentityRepository>();
builder.Services.AddScoped<IOrganisationLegalIdentityTypeRepository, OrganisationLegalIdentityTypeRepository>();
builder.Services.AddScoped<IOrganisationLegalIdentityTypeNameRepository, OrganisationLegalIdentityTypeNameRepository>();
builder.Services.AddScoped<IEMailRepository, EMailRepository>();
builder.Services.AddScoped<IWebsiteRepository, WebsiteRepository>();
builder.Services.AddScoped<IEMailTypeRepository, EMailTypeRepository>();
builder.Services.AddScoped<IEMailTypeNameRepository, EMailTypeNameRepository>();
builder.Services.AddScoped<IGenderRepository, GenderRepository>();
builder.Services.AddScoped<IGenderNameRepository, GenderNameRepository>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();
builder.Services.AddScoped<IBankAccountTypeRepository, BankAccountTypeRepository>();
builder.Services.AddScoped<IBankAccountTypeNameRepository, BankAccountTypeNameRepository>();
builder.Services.AddScoped<INaturalPersonRepository, NaturalPersonRepository>();
builder.Services.AddScoped<INaturalPersonFiscalProfileRepository, NaturalPersonFiscalProfileRepository>();
builder.Services.AddScoped<INaturalPersonIdentityRepository, NaturalPersonIdentityRepository>();
builder.Services.AddScoped<INaturalPersonIdentityTypeRepository, NaturalPersonIdentityTypeRepository>();
builder.Services.AddScoped<INaturalPersonIdentityTypeNameRepository, NaturalPersonIdentityTypeNameRepository>();
builder.Services.AddScoped<IPhoneRepository, PhoneRepository>();
builder.Services.AddScoped<IPhoneTypeRepository, PhoneTypeRepository>();
builder.Services.AddScoped<IPhoneTypeNameRepository, PhoneTypeNameRepository>();

builder.Services.AddScoped<IPersonUnitOfWork, PersonUnitOfWork>();

builder.Services.AddScoped<INaturalPersonService, NaturalPersonService>();
builder.Services.AddScoped<IOrganisationService, OrganisationService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IAddressTypeService, AddressTypeService>();
builder.Services.AddScoped<IBankAccountTypeService, BankAccountTypeService>();
builder.Services.AddScoped<IBankAccountService, BankAccountService>();
builder.Services.AddScoped<IBankAccountTypeNameService, BankAccountTypeNameService>();
builder.Services.AddScoped<IAddressTypeNameService, AddressTypeNameService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<IReferenceDatasClient, ReferenceDatasClient>()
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

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<NaturalPersonProfile>();
    cfg.AddProfile<OrganisationProfile>();
    cfg.AddProfile<AddressProfile>();
    cfg.AddProfile<AddressTypeProfile>();
    cfg.AddProfile<BankAccountTypeProfile>();
    cfg.AddProfile<BankAccountProfile>();
    cfg.AddProfile<AddressTypeNameProfile>();
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseCruxSuitsServiceDefaults();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.LogOnExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
