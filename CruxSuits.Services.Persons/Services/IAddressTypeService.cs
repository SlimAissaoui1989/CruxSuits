using CruxSuits.Shared.DTOs.Persons.AddressType;

namespace CruxSuits.Services.Persons.Services;

public interface IAddressTypeService
{
    Task<List<AddressTypeResponse>> GetAllAsync(string? personBaseType, string languageId, CancellationToken cancellationToken = default);
    Task<AddressTypeResponse> GetByIdAsync(int id, string languageId, CancellationToken cancellationToken = default);
    Task<AddressTypeResponse> CreateAsync(AddressTypeRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, UpdateAddressTypeRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(int id, CancellationToken cancellationToken = default);
}
