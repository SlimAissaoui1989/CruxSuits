using CruxIT.Library.DataToolkit.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using NaturalPersonEntity = CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities.NaturalPerson;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework;

public class PersonContext : CxDbContext
{
    public PersonContext()
        : base()
    {
    }

    public PersonContext(DbContextOptions options)
        : base(options)
    {
    }

    public PersonContext(string connectionString)
        : base(connectionString)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PersonBase>().HasQueryFilter(
            person => !person.IsDeleted
            && !person.Id.ToString().StartsWith("00000001-0001-0001-0001"));
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                    ?? throw new InvalidOperationException("Set ConnectionStrings__DefaultConnection for PersonContext."),
                option => option.UseCompatibilityLevel(120));
        }

        base.OnConfiguring(optionsBuilder);

#if DEBUG
        optionsBuilder.LogTo(Console.WriteLine);
#endif
    }

    public DbSet<Address> Addresses { get; set; } = null!;
    public DbSet<AddressType> AddressTypes { get; set; } = null!;
    public DbSet<AddressTypeName> AddressTypeNames { get; set; } = null!;
    public DbSet<Organisation> Organisations { get; set; } = null!;
    public DbSet<OrganisationType> OrganisationTypes { get; set; } = null!;
    public DbSet<OrganisationTypeName> OrganisationTypeNames { get; set; } = null!;
    public DbSet<OrganisationContact> OrganisationContacts { get; set; } = null!;
    public DbSet<OrganisationLegalIdentity> OrganisationLegalIdentities { get; set; } = null!;
    public DbSet<OrganisationLegalIdentityType> OrganisationLegalIdentityTypes { get; set; } = null!;
    public DbSet<OrganisationLegalIdentityTypeName> OrganisationLegalIdentityTypeNames { get; set; } = null!;
    public DbSet<EMail> EMails { get; set; } = null!;
    public DbSet<Website> Websites { get; set; } = null!;
    public DbSet<EMailType> EMailTypes { get; set; } = null!;
    public DbSet<EMailTypeName> EMailTypeNames { get; set; } = null!;
    public DbSet<Gender> Genders { get; set; } = null!;
    public DbSet<GenderName> GenderNames { get; set; } = null!;
    public DbSet<BankAccount> BankAccounts { get; set; } = null!;
    public DbSet<BankAccountType> BankAccountTypes { get; set; } = null!;
    public DbSet<BankAccountTypeName> BankAccountTypeNames { get; set; } = null!;
    public DbSet<NaturalPersonEntity> NaturalPersons { get; set; } = null!;
    public DbSet<NaturalPersonFiscalProfile> NaturalPersonFiscalProfiles { get; set; } = null!;
    public DbSet<NaturalPersonIdentity> NaturalPersonIdentities { get; set; } = null!;
    public DbSet<NaturalPersonIdentityType> NaturalPersonIdentityTypes { get; set; } = null!;
    public DbSet<NaturalPersonIdentityTypeName> NaturalPersonIdentityTypeNames { get; set; } = null!;
    public DbSet<Phone> Phones { get; set; } = null!;
    public DbSet<PhoneType> PhoneTypes { get; set; } = null!;
    public DbSet<PhoneTypeName> PhoneTypeNames { get; set; } = null!;
}
