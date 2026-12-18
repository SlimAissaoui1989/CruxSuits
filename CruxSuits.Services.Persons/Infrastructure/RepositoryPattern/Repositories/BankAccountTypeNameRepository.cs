using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class BankAccountTypeNameRepository : PersonEntityRepository<BankAccountTypeName, int>, IBankAccountTypeNameRepository
    {
        public BankAccountTypeNameRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
