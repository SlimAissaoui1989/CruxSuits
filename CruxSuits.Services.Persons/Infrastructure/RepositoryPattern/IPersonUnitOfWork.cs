using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern
{
    public interface IPersonUnitOfWork : IUnitOfWork
    {
        IAddressRepository Address { get; }
        IAddressTypeRepository AddressType { get; }
        IAddressTypeNameRepository AddressTypeName { get; }
        IOrganisationRepository Organisation { get; }
        IOrganisationTypeRepository OrganisationType { get; }
        IOrganisationTypeNameRepository OrganisationTypeName { get; }
        IOrganisationContactRepository OrganisationContact { get; }
        IOrganisationLegalIdentityRepository OrganisationLegalIdentity { get; }
        IOrganisationLegalIdentityTypeRepository OrganisationLegalIdentityType { get; }
        IOrganisationLegalIdentityTypeNameRepository OrganisationLegalIdentityTypeName { get; }
        IEMailRepository EMail { get; }
        IWebsiteRepository Website { get; }
        IEMailTypeRepository EMailType { get; }
        IEMailTypeNameRepository EMailTypeName { get; }
        IGenderRepository Gender { get; }
        IGenderNameRepository GenderName { get; }
        IBankAccountRepository BankAccount { get; }
        IBankAccountTypeRepository BankAccountType { get; }
        IBankAccountTypeNameRepository BankAccountTypeName { get; }
        INaturalPersonRepository NaturalPerson { get; }
        INaturalPersonFiscalProfileRepository NaturalPersonFiscalProfile { get; }
        INaturalPersonIdentityRepository NaturalPersonIdentity { get; }
        INaturalPersonIdentityTypeRepository NaturalPersonIdentityType { get; }
        INaturalPersonIdentityTypeNameRepository NaturalPersonIdentityTypeName { get; }
        IPhoneRepository Phone { get; }
        IPhoneTypeRepository PhoneType { get; }
        IPhoneTypeNameRepository PhoneTypeName { get; }
    }
}
