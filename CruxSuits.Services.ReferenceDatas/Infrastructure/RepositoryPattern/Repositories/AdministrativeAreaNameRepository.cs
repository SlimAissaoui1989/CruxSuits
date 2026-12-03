using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class AdministrativeAreaNameRepository : ReferenceDataEntityRepository<AdministrativeAreaName, int>, IAdministrativeAreaNameRepository
    {
        public AdministrativeAreaNameRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }
    }
}
