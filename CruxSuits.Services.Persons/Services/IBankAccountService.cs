using CruxSuits.Shared.DTOs.Persons.BankAccount;

namespace CruxSuits.Services.Persons.Services;

public interface IBankAccountService
{
    Task<List<BankAccountResponse>> GetAllAsync(string personBaseType, Guid personBaseId, CancellationToken cancellationToken);
    Task<BankAccountResponse> GetByIdAsync(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken);
    Task<BankAccountResponse> CreateAsync(string personBaseType, Guid personBaseId, BankAccountRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(string personBaseType, Guid personBaseId, int bankAccountId, BankAccountRequest request, CancellationToken cancellationToken);
    Task RemoveAsync(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken);
}
