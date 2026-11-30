using CruxSuits.Shared.DTOs.Persons.Organisation;

namespace CruxSuits.Services.Persons.Services;

public interface IOrganisationService
{
    Task<List<OrganisationResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<OrganisationResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OrganisationResponse> CreateAsync(OrganisationRequest request, CancellationToken cancellationToken = default);
    Task<OrganisationResponse> UpdateAsync(Guid id, UpdateOrganisationRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid id, CancellationToken cancellationToken = default);
}
