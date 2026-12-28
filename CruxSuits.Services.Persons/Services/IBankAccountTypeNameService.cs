using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

namespace CruxSuits.Services.Persons.Services;

public interface IBankAccountTypeNameService
{
    Task<List<BankAccountTypeNameResponse>> GetAllAsync(int bankAccountTypeId, CancellationToken cancellationToken = default);
    Task<BankAccountTypeNameResponse> GetByIdAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken = default);
    Task<BankAccountTypeNameResponse> CreateAsync(int bankAccountTypeId, BankAccountTypeNameRequest request, CancellationToken cancellationToken = default);
    Task UpdateAsync(int bankAccountTypeId, string languageId, UpdateBankAccountTypeNameRequest request, CancellationToken cancellationToken = default);
    Task RemoveAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken = default);
}
