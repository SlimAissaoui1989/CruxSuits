using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

[assembly: AssemblyFixture(typeof(CruxSuits.Services.Persons.Tests.IntegrationTests.PersonsIntegrationFixture))]

namespace CruxSuits.Services.Persons.Tests.IntegrationTests;

public sealed class PersonsIntegrationFixture : TestApiFixture<PersonContext>, IAsyncLifetime
{
    private readonly bool _seedAddressTypes;

    public PersonsIntegrationFixture() : this(true)
    {
    }

    internal PersonsIntegrationFixture(bool seedAddressTypes)
        : base("persons", "integration", databaseProvider: null, localConnectionString: null, factory: new PersonsApiFactory())
    {
        _seedAddressTypes = seedAddressTypes;
    }

    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());

    public static readonly Guid SeededNaturalPersonId = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public static readonly Guid SeededOrganisationId = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public static readonly Guid EmptyNaturalPersonId = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public static readonly Guid EmptyOrganisationId = Guid.Parse("20000000-0000-0000-0000-000000000002");

    public int NaturalPersonAddressId { get; private set; }
    public int OrganisationAddressId { get; private set; }
    public int NaturalPersonAddressTypeId { get; private set; }
    public int OrganisationAddressTypeId { get; private set; }
    public int SharedAddressTypeId { get; private set; }
    public int DeletedAddressTypeId { get; private set; }
    public int NaturalPersonBankAccountTypeId { get; private set; }
    public int OrganisationBankAccountTypeId { get; private set; }
    public int SharedBankAccountTypeId { get; private set; }
    public int DeletedBankAccountTypeId { get; private set; }
    public int NaturalPersonBankAccountId { get; private set; }
    public int SecondNaturalPersonBankAccountId { get; private set; }
    public int OrganisationBankAccountId { get; private set; }
    public int SecondOrganisationBankAccountId { get; private set; }

    protected override string GetDefaultLanguageId() => "en";

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();

        context.Add(new OrganisationType { CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);

        context.AddRange(
            new NaturalPerson
            {
                Id = SeededNaturalPersonId,
                FirstName = "Alice",
                LastName = "Martin",
                DisplayName = "Alice Martin",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Organisation
            {
                Id = SeededOrganisationId,
                DisplayName = "Northwind Group",
                AlternateName = "Northwind",
                OrganisationTypeId = 1,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new NaturalPerson { Id = EmptyNaturalPersonId, FirstName = "Emma", LastName = "Bernard", DisplayName = "Emma Bernard", CreatedDate = DateTime.UtcNow },
            new Organisation { Id = EmptyOrganisationId, DisplayName = "Empty Organisation", OrganisationTypeId = 1, CreatedDate = DateTime.UtcNow });
        await context.SaveChangesAsync(cancellationToken);

        if (!_seedAddressTypes)
            return;

        var naturalBankType = new BankAccountType { IsNaturalPersonBankAccountType = true, CreatedDate = DateTime.UtcNow };
        var organisationBankType = new BankAccountType { IsOrganisationBankAccountType = true, CreatedDate = DateTime.UtcNow };
        var sharedBankType = new BankAccountType { IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true, CreatedDate = DateTime.UtcNow };
        var deletedBankType = new BankAccountType { IsNaturalPersonBankAccountType = true, IsDeleted = true, CreatedDate = DateTime.UtcNow };
        context.AddRange(naturalBankType, organisationBankType, sharedBankType, deletedBankType);
        await context.SaveChangesAsync(cancellationToken);
        context.AddRange(
            new BankAccountTypeName { BankAccountTypeId = naturalBankType.Id, LanguageId = "en", Name = "Personal account" },
            new BankAccountTypeName { BankAccountTypeId = naturalBankType.Id, LanguageId = "fr", Name = "Compte personnel" },
            new BankAccountTypeName { BankAccountTypeId = naturalBankType.Id, LanguageId = "ar", Name = "حساب شخصي" },
            new BankAccountTypeName { BankAccountTypeId = organisationBankType.Id, LanguageId = "en", Name = "Business account" },
            new BankAccountTypeName { BankAccountTypeId = sharedBankType.Id, LanguageId = "en", Name = "Shared account" });
        NaturalPersonBankAccountTypeId = naturalBankType.Id;
        OrganisationBankAccountTypeId = organisationBankType.Id;
        SharedBankAccountTypeId = sharedBankType.Id;
        DeletedBankAccountTypeId = deletedBankType.Id;

        var naturalAccount = new BankAccount { PersonBaseId = SeededNaturalPersonId, BankAccountTypeId = naturalBankType.Id, Iban = "TEST-NAT-0001", BankName = "Personal Bank", CountryId = 1 };
        var secondNaturalAccount = new BankAccount { PersonBaseId = SeededNaturalPersonId, BankAccountTypeId = sharedBankType.Id, Iban = "TEST-NAT-0002", BankName = "Shared Bank", CountryId = 2 };
        var organisationAccount = new BankAccount { PersonBaseId = SeededOrganisationId, BankAccountTypeId = organisationBankType.Id, Iban = "TEST-ORG-0001", BankName = "Business Bank", CountryId = 1 };
        var secondOrganisationAccount = new BankAccount { PersonBaseId = SeededOrganisationId, BankAccountTypeId = sharedBankType.Id, Iban = "TEST-ORG-0002", BankName = "Shared Bank", CountryId = 2 };
        context.AddRange(naturalAccount, secondNaturalAccount, organisationAccount, secondOrganisationAccount);
        await context.SaveChangesAsync(cancellationToken);
        NaturalPersonBankAccountId = naturalAccount.Id;
        SecondNaturalPersonBankAccountId = secondNaturalAccount.Id;
        OrganisationBankAccountId = organisationAccount.Id;
        SecondOrganisationBankAccountId = secondOrganisationAccount.Id;

        var naturalPersonAddressType = new AddressType { IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow };
        var organisationAddressType = new AddressType { IsOrganisationAddressType = true, CreatedDate = DateTime.UtcNow };
        var sharedAddressType = new AddressType { IsNaturalPersonAddressType = true, IsOrganisationAddressType = true, CreatedDate = DateTime.UtcNow };
        var deletedAddressType = new AddressType { IsNaturalPersonAddressType = true, IsOrganisationAddressType = true, IsDeleted = true, CreatedDate = DateTime.UtcNow };
        context.AddRange(naturalPersonAddressType, organisationAddressType, sharedAddressType, deletedAddressType);
        await context.SaveChangesAsync(cancellationToken);

        context.AddRange(
            new AddressTypeName { AddressTypeId = naturalPersonAddressType.Id, LanguageId = "en", Name = "Home" },
            new AddressTypeName { AddressTypeId = naturalPersonAddressType.Id, LanguageId = "fr", Name = "Domicile" },
            new AddressTypeName { AddressTypeId = naturalPersonAddressType.Id, LanguageId = "ar", Name = "المنزل" },
            new AddressTypeName { AddressTypeId = organisationAddressType.Id, LanguageId = "en", Name = "Registered Office" },
            new AddressTypeName { AddressTypeId = organisationAddressType.Id, LanguageId = "fr", Name = "Siège social" },
            new AddressTypeName { AddressTypeId = organisationAddressType.Id, LanguageId = "ar", Name = "المكتب المسجل" },
            new AddressTypeName { AddressTypeId = sharedAddressType.Id, LanguageId = "en", Name = "Shared address" },
            new AddressTypeName { AddressTypeId = deletedAddressType.Id, LanguageId = "en", Name = "Deleted address" });

        var naturalPersonAddress = new Address { PersonBaseId = SeededNaturalPersonId, AddressString = "12 Main Street", PostalCode = "1000", LocalityId = "TN-TU-BRD", AddressTypeId = naturalPersonAddressType.Id };
        var organisationAddress = new Address { PersonBaseId = SeededOrganisationId, AddressString = "24 Office Street", PostalCode = "1000", LocalityId = "TN-TU-BRD", AddressTypeId = organisationAddressType.Id };
        context.AddRange(naturalPersonAddress, organisationAddress);
        await context.SaveChangesAsync(cancellationToken);

        NaturalPersonAddressTypeId = naturalPersonAddressType.Id;
        OrganisationAddressTypeId = organisationAddressType.Id;
        SharedAddressTypeId = sharedAddressType.Id;
        DeletedAddressTypeId = deletedAddressType.Id;
        NaturalPersonAddressId = naturalPersonAddress.Id;
        OrganisationAddressId = organisationAddress.Id;
    }
}
