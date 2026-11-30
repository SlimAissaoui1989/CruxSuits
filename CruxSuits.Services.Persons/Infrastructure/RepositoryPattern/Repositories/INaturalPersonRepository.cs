using NaturalPersonEntity = CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities.NaturalPerson;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public interface INaturalPersonRepository : IPersonBaseRepository<NaturalPersonEntity>
    {
    }
}
