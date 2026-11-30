using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationContactRepository : PersonEntityRepository<int, OrganisationContact>, IOrganisationContactRepository
    {
        public OrganisationContactRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
