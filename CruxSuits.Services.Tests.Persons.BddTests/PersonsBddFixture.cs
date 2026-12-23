using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Persons.Tests.BddTests;

public sealed class PersonsBddFixture(bool seedAddressTypes = true, bool shared = false)
    : TestApiFixture<PersonContext>("persons", "bdd", databaseProvider: null, localConnectionString: null, factory: new PersonsBddApiFactory())
{
    private static readonly Lazy<Task<PersonsBddFixture>> SharedFixture = new(async () =>
    {
        var fixture = new PersonsBddFixture(shared: true);
        try
        {
            await fixture.InitializeAsync();
            return fixture;
        }
        catch
        {
            await fixture.DisposeAsync();
            throw;
        }
    }, LazyThreadSafetyMode.ExecutionAndPublication);

    private readonly bool _shared = shared;
    private readonly bool _seedAddressTypes = seedAddressTypes;

    public int SharedAddressTypeId { get; private set; }
    public int DeletedAddressTypeId { get; private set; }
    public int ExistingAddressTypeId { get; private set; }
    public Guid PrimaryNaturalPersonId { get; } = Guid.Parse("10000000-0000-0000-0000-000000000001");
    public Guid SecondaryNaturalPersonId { get; } = Guid.Parse("10000000-0000-0000-0000-000000000002");
    public Guid PrimaryOrganisationId { get; } = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public Guid SecondaryOrganisationId { get; } = Guid.Parse("20000000-0000-0000-0000-000000000002");
    public int PrimaryNaturalPersonAddressId { get; private set; }
    public int PrimaryOrganisationAddressId { get; private set; }

    public static Task<PersonsBddFixture> GetSharedAsync() => SharedFixture.Value;

    public static async Task DisposeSharedAsync()
    {
        if (SharedFixture.IsValueCreated)
            await (await SharedFixture.Value).DisposeAsync();
    }

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        EnvironmentVariables["RabbitMq__ConnectionUri"] = " ";
        EnvironmentVariables["ConnectionStrings__Redis"] = " ";
        EnvironmentVariables["Localization__DefaultLanguageId"] = "en";
        return Task.CompletedTask;
    }

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();

        context.Add(new OrganisationType { CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);

        if (_shared)
        {
            var standardTypes = new[]
            {
                CreateAddressType(false, true, "Registered Office", "Siège social", "المكتب المسجل"),
                CreateAddressType(false, true, "Billing", "Facturation", "الفوترة"),
                CreateAddressType(false, true, "Shipping", "Expédition", "الشحن"),
                CreateAddressType(true, false, "Home", "Domicile", "المنزل"),
                CreateAddressType(true, false, "Work", "Travail", "العمل"),
                CreateAddressType(true, false, "Mailing", "Adresse postale", "العنوان البريدي")
            };
            foreach (var addressType in standardTypes)
            {
                context.Add(addressType);
                await context.SaveChangesAsync(cancellationToken);
            }

            var sharedAddressType = CreateAddressType(true, true, "Shared address");
            context.Add(sharedAddressType);
            await context.SaveChangesAsync(cancellationToken);
            SharedAddressTypeId = sharedAddressType.Id;

            var deletedAddressType = CreateAddressType(true, false, "Deleted address", isDeleted: true);
            context.Add(deletedAddressType);
            await context.SaveChangesAsync(cancellationToken);
            DeletedAddressTypeId = deletedAddressType.Id;

            var existingAddressType = CreateAddressType(true, false, "Existing address");
            context.Add(existingAddressType);
            await context.SaveChangesAsync(cancellationToken);
            ExistingAddressTypeId = existingAddressType.Id;

            var primaryPerson = new NaturalPerson
            {
                Id = PrimaryNaturalPersonId,
                FirstName = "Alice",
                LastName = "Martin",
                DisplayName = "Alice Martin",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            };
            var primaryOrganisation = new Organisation
            {
                Id = PrimaryOrganisationId,
                DisplayName = "Northwind Group",
                AlternateName = "Northwind",
                OrganisationTypeId = 1,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            };
            context.AddRange(
                primaryPerson,
                primaryOrganisation,
                new NaturalPerson
                {
                    Id = SecondaryNaturalPersonId,
                    FirstName = "Emma",
                    LastName = "Bernard",
                    DisplayName = "Emma Bernard",
                    CreatedDate = DateTime.UtcNow
                },
                new Organisation
                {
                    Id = SecondaryOrganisationId,
                    DisplayName = "Empty Organisation",
                    OrganisationTypeId = 1,
                    CreatedDate = DateTime.UtcNow
                });
            await context.SaveChangesAsync(cancellationToken);

            var primaryPersonAddress = new Address
            {
                PersonBaseId = PrimaryNaturalPersonId,
                AddressString = "12 Main Street",
                PostalCode = "1000",
                LocalityId = "TN-TU-BRD",
                AddressTypeId = 4
            };
            var primaryOrganisationAddress = new Address
            {
                PersonBaseId = PrimaryOrganisationId,
                AddressString = "12 Main Street",
                PostalCode = "1000",
                LocalityId = "TN-TU-BRD",
                AddressTypeId = 1
            };
            context.AddRange(primaryPersonAddress, primaryOrganisationAddress);
            await context.SaveChangesAsync(cancellationToken);
            PrimaryNaturalPersonAddressId = primaryPersonAddress.Id;
            PrimaryOrganisationAddressId = primaryOrganisationAddress.Id;
            return;
        }

        if (!_seedAddressTypes)
        {
            return;
        }

        context.AddRange(
            new AddressType { IsOrganisationAddressType = false, IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false },
            new AddressType { IsOrganisationAddressType = true, IsNaturalPersonAddressType = false, CreatedDate = DateTime.UtcNow, IsDeleted = false },
            new AddressType { IsOrganisationAddressType = true, IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);

        // The first natural person address type must have ID 4, as expected by the scenarios.
        context.Add(new AddressType { IsNaturalPersonAddressType = true, CreatedDate = DateTime.UtcNow, IsDeleted = false });
        await context.SaveChangesAsync(cancellationToken);
    }

    private static AddressType CreateAddressType(bool naturalPerson, bool organisation, string englishName,
        string? frenchName = null, string? arabicName = null, bool isDeleted = false)
    {
        var names = new List<AddressTypeName>
        {
            new() { LanguageId = "en", Name = englishName }
        };
        if (frenchName is not null)
            names.Add(new AddressTypeName { LanguageId = "fr", Name = frenchName });
        if (arabicName is not null)
            names.Add(new AddressTypeName { LanguageId = "ar", Name = arabicName });

        return new AddressType
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = isDeleted,
            Names = names
        };
    }
}
