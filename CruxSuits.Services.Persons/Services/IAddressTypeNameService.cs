using CruxSuits.Shared.DTOs.Persons.AddressTypeName;

namespace CruxSuits.Services.Persons.Services;

public interface IAddressTypeNameService
{
    Task<List<AddressTypeNameResponse>> GetAllAsync(int addressTypeId, CancellationToken cancellationToken = default);
    Task<AddressTypeNameResponse> GetByIdAsync(int addressTypeId, string languageId, CancellationToken cancellationToken = default);
    Task<AddressTypeNameResponse> CreateAsync(int addressTypeId, AddressTypeNameRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int addressTypeId, string languageId, UpdateAddressTypeNameRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(int addressTypeId, string languageId, CancellationToken cancellationToken = default);
}
