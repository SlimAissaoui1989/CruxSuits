using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern
{
    public interface IPersonUnitOfWork : IUnitOfWork<PersonContext>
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
        IEMailRepository EMail { get; }
        IGenderRepository Gender { get; }
        IIBANRepository IBAN { get; }
        INaturalPersonRepository NaturalPerson { get; }
        INaturalPersonIdentityRepository NaturalPersonIdentity { get; }
        INaturalPersonIdentityTypeRepository NaturalPersonIdentityType { get; }
        IPhoneRepository Phone { get; }
        IPhoneTypeRepository PhoneType { get; }
    }
}
