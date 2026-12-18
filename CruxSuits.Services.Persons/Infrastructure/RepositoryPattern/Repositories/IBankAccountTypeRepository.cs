using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public interface IBankAccountTypeRepository : IPersonRepository<BankAccountType, int>
    {
    }
}
