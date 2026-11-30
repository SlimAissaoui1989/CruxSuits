using CruxIT.Library.DataToolkit.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using NaturalPersonEntity = CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities.NaturalPerson;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework
{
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

            // Keep the existing database table names while the CLR model uses the more specific names.
            modelBuilder.Entity<NaturalPerson>().ToTable("Persons");
            modelBuilder.Entity<Organisation>().ToTable("Companies");
            modelBuilder.Entity<OrganisationContact>().ToTable("CompanyContacts");
            modelBuilder.Entity<OrganisationLegalIdentity>().ToTable("CompanyLegalIdentities");
            modelBuilder.Entity<OrganisationLegalIdentityType>().ToTable("CompanyLegalIdentityTypes");
            modelBuilder.Entity<NaturalPersonIdentity>().ToTable("PersonIdentities");
            modelBuilder.Entity<NaturalPersonIdentityType>().ToTable("PersonIdentityTypes");

            modelBuilder.Entity<PersonBase>().HasQueryFilter(
                person => !person.IsDeleted
                && !person.Id.ToString().StartsWith("00000001-0001-0001-0001"));
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=localhost;Initial Catalog=PersonDB;User ID=sa;Password=123;Encrypt=True;TrustServerCertificate=True;",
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
        public DbSet<EMail> EMails { get; set; } = null!;
        public DbSet<Gender> Genders { get; set; } = null!;
        public DbSet<IBAN> IBANs { get; set; } = null!;
        public DbSet<NaturalPersonEntity> NaturalPersons { get; set; } = null!;
        public DbSet<NaturalPersonIdentity> NaturalPersonIdentities { get; set; } = null!;
        public DbSet<NaturalPersonIdentityType> NaturalPersonIdentityTypes { get; set; } = null!;
        public DbSet<Phone> Phones { get; set; } = null!;
        public DbSet<PhoneType> PhoneTypes { get; set; } = null!;
    }
}
