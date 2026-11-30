using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationLegalIdentityRepository : PersonEntityRepository<int, OrganisationLegalIdentity>, IOrganisationLegalIdentityRepository
    {
        public OrganisationLegalIdentityRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
