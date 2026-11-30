using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationTypeNameRepository : PersonEntityRepository<int, OrganisationTypeName>, IOrganisationTypeNameRepository
    {
        public OrganisationTypeNameRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
