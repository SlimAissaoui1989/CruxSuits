using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class OrganisationLegalIdentityRepository : PersonEntityRepository<OrganisationLegalIdentity, int>, IOrganisationLegalIdentityRepository
    {
        public OrganisationLegalIdentityRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
