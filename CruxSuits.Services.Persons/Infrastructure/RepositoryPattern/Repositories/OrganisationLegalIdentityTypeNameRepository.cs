using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationLegalIdentityTypeNameRepository : PersonEntityRepository<OrganisationLegalIdentityTypeName, int>, IOrganisationLegalIdentityTypeNameRepository
    {
        public OrganisationLegalIdentityTypeNameRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
