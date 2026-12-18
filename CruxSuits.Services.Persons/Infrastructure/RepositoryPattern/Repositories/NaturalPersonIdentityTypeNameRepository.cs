using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class NaturalPersonIdentityTypeNameRepository : PersonEntityRepository<NaturalPersonIdentityTypeName, int>, INaturalPersonIdentityTypeNameRepository
    {
        public NaturalPersonIdentityTypeNameRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
