using CruxSuits.Shared.DTOs.Persons.Person;

namespace CruxSuits.Services.Persons.Services
{
    public interface IPersonService
    {
        Task<List<PersonResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<PersonResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<PersonResponse> CreateAsync(PersonRequest request, CancellationToken cancellationToken = default);
        Task<PersonResponse> UpdateAsync(Guid id, UpdatePersonRequest request, CancellationToken cancellationToken = default);
        Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
