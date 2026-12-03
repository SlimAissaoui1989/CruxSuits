using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class NaturalPersonIdentityRepository : PersonEntityRepository<NaturalPersonIdentity, int>, INaturalPersonIdentityRepository
    {
        public NaturalPersonIdentityRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
