using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationLegalIdentityTypeRepository : PersonEntityRepository<string, OrganisationLegalIdentityType>, IOrganisationLegalIdentityTypeRepository
    {
        public OrganisationLegalIdentityTypeRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
