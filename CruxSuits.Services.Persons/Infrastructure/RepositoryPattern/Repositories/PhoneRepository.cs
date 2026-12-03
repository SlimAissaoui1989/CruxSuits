using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class PhoneRepository : PersonEntityRepository<Phone, int>, IPhoneRepository
    {
        public PhoneRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
