using CruxSuits.Shared.DTOs.Persons.BankAccountType;

namespace CruxSuits.Services.Persons.Services;

public interface IBankAccountTypeService
{
    Task<List<BankAccountTypeResponse>> GetAllAsync(string? personBaseType, string languageId, CancellationToken cancellationToken = default);
    Task<BankAccountTypeResponse> GetByIdAsync(int id, string languageId, CancellationToken cancellationToken = default);
    Task<BankAccountTypeResponse> CreateAsync(BankAccountTypeRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, BankAccountTypeRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(int id, CancellationToken cancellationToken = default);
}
