using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class LocalityNameRepository : ReferenceDataEntityRepository<LocalityName, int>, ILocalityNameRepository
    {
        public LocalityNameRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }
    }
}
