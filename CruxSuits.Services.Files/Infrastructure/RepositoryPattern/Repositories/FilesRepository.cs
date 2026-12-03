using AutoMapper;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;

namespace CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories
{
    public class FilesRepository<TEntity, TKey> : Repository<TEntity, TKey>, IFilesEntityRepository<TEntity, TKey>
        where TKey : IEquatable<TKey>
        where TEntity : class, IEntityBase<TKey>
    {
        public FilesRepository(IFilesUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }
    }
}
