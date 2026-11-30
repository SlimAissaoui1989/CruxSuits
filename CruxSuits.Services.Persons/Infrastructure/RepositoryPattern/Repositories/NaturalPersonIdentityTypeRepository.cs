using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class NaturalPersonIdentityTypeRepository : PersonEntityRepository<string, NaturalPersonIdentityType>, INaturalPersonIdentityTypeRepository
    {
        public NaturalPersonIdentityTypeRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
