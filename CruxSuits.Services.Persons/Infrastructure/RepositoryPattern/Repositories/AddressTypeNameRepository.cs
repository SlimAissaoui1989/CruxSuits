using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class AddressTypeNameRepository : PersonEntityRepository<int, AddressTypeName>, IAddressTypeNameRepository
    {
        public AddressTypeNameRepository(IPersonUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
