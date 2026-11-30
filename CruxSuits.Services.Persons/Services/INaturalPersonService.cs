using CruxSuits.Shared.DTOs.Persons.NaturalPerson;

namespace CruxSuits.Services.Persons.Services
{
    public interface INaturalPersonService
    {
        Task<List<NaturalPersonResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<NaturalPersonResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<NaturalPersonResponse> CreateAsync(NaturalPersonRequest request, CancellationToken cancellationToken = default);
        Task<NaturalPersonResponse> UpdateAsync(Guid id, UpdateNaturalPersonRequest request, CancellationToken cancellationToken = default);
        Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
