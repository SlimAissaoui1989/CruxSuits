using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class PersonEntityRepository<TEntity, TKey> : Repository<TEntity, TKey>, IPersonRepository<TEntity, TKey>
        where TKey : IEquatable<TKey>
        where TEntity : class, IEntityBase<TKey>
    {
        protected IMapper ProjectionMapper { get; }

        public PersonEntityRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            ProjectionMapper = mapper;
        }
    }
}
