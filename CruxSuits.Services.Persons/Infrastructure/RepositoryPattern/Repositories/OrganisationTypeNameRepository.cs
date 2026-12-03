using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationTypeNameRepository : PersonEntityRepository<OrganisationTypeName, int>, IOrganisationTypeNameRepository
    {
        public OrganisationTypeNameRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
