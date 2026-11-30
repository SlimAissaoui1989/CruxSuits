using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class NaturalPersonIdentityRepository : PersonEntityRepository<int, NaturalPersonIdentity>, INaturalPersonIdentityRepository
    {
        public NaturalPersonIdentityRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
