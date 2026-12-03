using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class ReferenceDataEntityRepository<TEntity, TKey> : Repository<TEntity, TKey>, IReferenceDataEntityRepository<TEntity, TKey>
        where TKey : IEquatable<TKey>
        where TEntity : class, IEntityBase<TKey>
    {
        protected IMapper ProjectionMapper { get; }

        public ReferenceDataEntityRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
            ProjectionMapper = mapper;
        }
    }
}
