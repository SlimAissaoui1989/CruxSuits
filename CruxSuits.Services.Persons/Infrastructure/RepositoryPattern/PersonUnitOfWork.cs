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
        private IEMailRepository? _EMail;
        private IGenderRepository? _Gender;
        private IIBANRepository? _IBAN;
        private INaturalPersonRepository? _NaturalPerson;
        private INaturalPersonIdentityRepository? _NaturalPersonIdentity;
        private INaturalPersonIdentityTypeRepository? _NaturalPersonIdentityType;
        private IPhoneRepository? _Phone;
        private IPhoneTypeRepository? _PhoneType;

        public PersonUnitOfWork(PersonContext context, IMapper mapper, IServiceProvider serviceProvider) : base(context, mapper)
        {
#if DEBUG
            context.Database.EnsureCreated();
#endif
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
        public IEMailRepository EMail => _EMail ??= _serviceProvider.GetRequiredService<IEMailRepository>();
        public IGenderRepository Gender => _Gender ??= _serviceProvider.GetRequiredService<IGenderRepository>();
        public IIBANRepository IBAN => _IBAN ??= _serviceProvider.GetRequiredService<IIBANRepository>();
        public INaturalPersonRepository NaturalPerson => _NaturalPerson ??= _serviceProvider.GetRequiredService<INaturalPersonRepository>();
        public INaturalPersonIdentityRepository NaturalPersonIdentity => _NaturalPersonIdentity ??= _serviceProvider.GetRequiredService<INaturalPersonIdentityRepository>();
        public INaturalPersonIdentityTypeRepository NaturalPersonIdentityType => _NaturalPersonIdentityType ??= _serviceProvider.GetRequiredService<INaturalPersonIdentityTypeRepository>();
        public IPhoneRepository Phone => _Phone ??= _serviceProvider.GetRequiredService<IPhoneRepository>();
        public IPhoneTypeRepository PhoneType => _PhoneType ??= _serviceProvider.GetRequiredService<IPhoneTypeRepository>();
    }
}
