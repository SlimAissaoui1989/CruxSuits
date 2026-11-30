using CruxSuits.Shared.DTOs.Persons.Address;

namespace CruxSuits.Services.Persons.Services;

public interface IAddressService
{
    Task<List<AddressResponse>> GetAllAsync(string personBaseType, Guid personBaseId, string languageId, CancellationToken cancellationToken);
    Task<AddressResponse> GetByIdAsync(string personBaseType, Guid personBaseId, int addressId, string languageId, CancellationToken cancellationToken);
    Task<AddressResponse> CreateAsync(string personBaseType, Guid personBaseId, AddressRequest request, string languageId, CancellationToken cancellationToken);
    Task UpdateAsync(string personBaseType, Guid personBaseId, int addressId, UpdateAddressRequest request, CancellationToken cancellationToken);
    Task RemoveAsync(string personBaseType, Guid personBaseId, int addressId, CancellationToken cancellationToken);
}
