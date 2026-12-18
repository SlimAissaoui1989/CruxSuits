using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern
{
    public class PersonUnitOfWork : UnitOfWork, IPersonUnitOfWork
    {
        private readonly IServiceProvider _serviceProvider;

        private IAddressRepository? _Address;
        private IAddressTypeRepository? _AddressType;
        private IAddressTypeNameRepository? _AddressTypeName;
        private IOrganisationRepository? _Organisation;
        private IOrganisationTypeRepository? _OrganisationType;
        private IOrganisationTypeNameRepository? _OrganisationTypeName;
        private IOrganisationContactRepository? _OrganisationContact;
        private IOrganisationLegalIdentityRepository? _OrganisationLegalIdentity;
        private IOrganisationLegalIdentityTypeRepository? _OrganisationLegalIdentityType;
        private IOrganisationLegalIdentityTypeNameRepository? _OrganisationLegalIdentityTypeName;
        private IEMailRepository? _EMail;
        private IWebsiteRepository? _Website;
        private IEMailTypeRepository? _EMailType;
        private IEMailTypeNameRepository? _EMailTypeName;
        private IGenderRepository? _Gender;
        private IGenderNameRepository? _GenderName;
        private IBankAccountRepository? _BankAccount;
        private IBankAccountTypeRepository? _BankAccountType;
        private IBankAccountTypeNameRepository? _BankAccountTypeName;
        private INaturalPersonRepository? _NaturalPerson;
        private INaturalPersonFiscalProfileRepository? _NaturalPersonFiscalProfile;
        private INaturalPersonIdentityRepository? _NaturalPersonIdentity;
        private INaturalPersonIdentityTypeRepository? _NaturalPersonIdentityType;
        private INaturalPersonIdentityTypeNameRepository? _NaturalPersonIdentityTypeName;
        private IPhoneRepository? _Phone;
        private IPhoneTypeRepository? _PhoneType;
        private IPhoneTypeNameRepository? _PhoneTypeName;

        public PersonUnitOfWork(PersonContext context, IMapper mapper, IServiceProvider serviceProvider) : base(context, mapper)
        {
            _serviceProvider = serviceProvider;
        }

        public IAddressRepository Address => _Address ??= _serviceProvider.GetRequiredService<IAddressRepository>();
        public IAddressTypeRepository AddressType => _AddressType ??= _serviceProvider.GetRequiredService<IAddressTypeRepository>();
        public IAddressTypeNameRepository AddressTypeName => _AddressTypeName ??= _serviceProvider.GetRequiredService<IAddressTypeNameRepository>();
        public IOrganisationRepository Organisation => _Organisation ??= _serviceProvider.GetRequiredService<IOrganisationRepository>();
        public IOrganisationTypeRepository OrganisationType => _OrganisationType ??= _serviceProvider.GetRequiredService<IOrganisationTypeRepository>();
        public IOrganisationTypeNameRepository OrganisationTypeName => _OrganisationTypeName ??= _serviceProvider.GetRequiredService<IOrganisationTypeNameRepository>();
        public IOrganisationContactRepository OrganisationContact => _OrganisationContact ??= _serviceProvider.GetRequiredService<IOrganisationContactRepository>();
        public IOrganisationLegalIdentityRepository OrganisationLegalIdentity => _OrganisationLegalIdentity ??= _serviceProvider.GetRequiredService<IOrganisationLegalIdentityRepository>();
        public IOrganisationLegalIdentityTypeRepository OrganisationLegalIdentityType => _OrganisationLegalIdentityType ??= _serviceProvider.GetRequiredService<IOrganisationLegalIdentityTypeRepository>();
        public IOrganisationLegalIdentityTypeNameRepository OrganisationLegalIdentityTypeName => _OrganisationLegalIdentityTypeName ??= _serviceProvider.GetRequiredService<IOrganisationLegalIdentityTypeNameRepository>();
        public IEMailRepository EMail => _EMail ??= _serviceProvider.GetRequiredService<IEMailRepository>();
        public IWebsiteRepository Website => _Website ??= _serviceProvider.GetRequiredService<IWebsiteRepository>();
        public IEMailTypeRepository EMailType => _EMailType ??= _serviceProvider.GetRequiredService<IEMailTypeRepository>();
        public IEMailTypeNameRepository EMailTypeName => _EMailTypeName ??= _serviceProvider.GetRequiredService<IEMailTypeNameRepository>();
        public IGenderRepository Gender => _Gender ??= _serviceProvider.GetRequiredService<IGenderRepository>();
        public IGenderNameRepository GenderName => _GenderName ??= _serviceProvider.GetRequiredService<IGenderNameRepository>();
        public IBankAccountRepository BankAccount => _BankAccount ??= _serviceProvider.GetRequiredService<IBankAccountRepository>();
        public IBankAccountTypeRepository BankAccountType => _BankAccountType ??= _serviceProvider.GetRequiredService<IBankAccountTypeRepository>();
        public IBankAccountTypeNameRepository BankAccountTypeName => _BankAccountTypeName ??= _serviceProvider.GetRequiredService<IBankAccountTypeNameRepository>();
        public INaturalPersonRepository NaturalPerson => _NaturalPerson ??= _serviceProvider.GetRequiredService<INaturalPersonRepository>();
        public INaturalPersonFiscalProfileRepository NaturalPersonFiscalProfile => _NaturalPersonFiscalProfile ??= _serviceProvider.GetRequiredService<INaturalPersonFiscalProfileRepository>();
        public INaturalPersonIdentityRepository NaturalPersonIdentity => _NaturalPersonIdentity ??= _serviceProvider.GetRequiredService<INaturalPersonIdentityRepository>();
        public INaturalPersonIdentityTypeRepository NaturalPersonIdentityType => _NaturalPersonIdentityType ??= _serviceProvider.GetRequiredService<INaturalPersonIdentityTypeRepository>();
        public INaturalPersonIdentityTypeNameRepository NaturalPersonIdentityTypeName => _NaturalPersonIdentityTypeName ??= _serviceProvider.GetRequiredService<INaturalPersonIdentityTypeNameRepository>();
        public IPhoneRepository Phone => _Phone ??= _serviceProvider.GetRequiredService<IPhoneRepository>();
        public IPhoneTypeRepository PhoneType => _PhoneType ??= _serviceProvider.GetRequiredService<IPhoneTypeRepository>();
        public IPhoneTypeNameRepository PhoneTypeName => _PhoneTypeName ??= _serviceProvider.GetRequiredService<IPhoneTypeNameRepository>();
    }
}
