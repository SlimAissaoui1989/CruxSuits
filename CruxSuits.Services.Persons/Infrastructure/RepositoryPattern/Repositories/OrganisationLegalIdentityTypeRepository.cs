using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationLegalIdentityTypeRepository : PersonEntityRepository<OrganisationLegalIdentityType, string>, IOrganisationLegalIdentityTypeRepository
    {
        public OrganisationLegalIdentityTypeRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
