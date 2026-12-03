using AutoMapper;
using CruxSuits.Services.Identities.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Identities.Infrastructure.RepositoryPattern.Repositories
{
    public class RefreshTokenRepository : IdentityRepository<RefreshToken, long>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(IIdentityUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }
    }
}
