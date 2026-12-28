using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.BankAccount;

namespace CruxSuits.Services.Persons.Services;

public sealed class BankAccountService(IPersonUnitOfWork unitOfWork, IMapper mapper) : IBankAccountService
{
    public async Task<List<BankAccountResponse>> GetAllAsync(string personBaseType, Guid personBaseId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        return await unitOfWork.BankAccount.GetAllAsync<BankAccountResponse>(
            account => account.PersonBaseId == personBaseId, cancellationToken);
    }

    public async Task<BankAccountResponse> GetByIdAsync(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var account = await GetOwnedAccountAsync(personBaseId, bankAccountId, cancellationToken);
        return mapper.Map<BankAccountResponse>(account);
    }

    public async Task<BankAccountResponse> CreateAsync(string personBaseType, Guid personBaseId, BankAccountRequest request, CancellationToken cancellationToken)
    {
        var owner = await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        await ValidateTypeAsync(owner, request, cancellationToken);

        var account = mapper.Map<BankAccount>(request);
        account.PersonBaseId = owner.Id;
        var created = await unitOfWork.BankAccount.AddAsync(account, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<BankAccountResponse>(created);
    }

    public async Task UpdateAsync(string personBaseType, Guid personBaseId, int bankAccountId, BankAccountRequest request, CancellationToken cancellationToken)
    {
        var owner = await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var account = await GetOwnedAccountAsync(owner.Id, bankAccountId, cancellationToken);
        await ValidateTypeAsync(owner, request, cancellationToken);

        mapper.Map(request, account);
        await unitOfWork.BankAccount.UpdateAsync(account, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string personBaseType, Guid personBaseId, int bankAccountId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var account = await GetOwnedAccountAsync(personBaseId, bankAccountId, cancellationToken);
        await unitOfWork.BankAccount.RemoveAsync(account, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<PersonBase> GetOwnerAsync(string personBaseType, Guid personBaseId, CancellationToken cancellationToken)
    {
        PersonBase? owner = personBaseType.ToLowerInvariant() switch
        {
            "persons" => await unitOfWork.NaturalPerson.GetByIdOrDefaultAsync(personBaseId, cancellationToken),
            "organisations" => await unitOfWork.Organisation.GetByIdOrDefaultAsync(personBaseId, cancellationToken),
            _ => null
        };
        return owner ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    private async Task<BankAccount> GetOwnedAccountAsync(Guid ownerId, int bankAccountId, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.BankAccount.GetByIdOrDefaultAsync(bankAccountId, cancellationToken);
        if (account is null || !BankAccountOwnership.BelongsTo(account.PersonBaseId, ownerId))
            throw new CxException(CxHttpStatusCode.NotFound);

        return account;
    }

    private async Task ValidateTypeAsync(PersonBase owner, BankAccountRequest request, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.BankAccountType.GetByIdOrDefaultAsync(request.BankAccountTypeId, cancellationToken);
        if (type is null || type.IsDeleted)
            throw new CxException(CxHttpStatusCode.BadRequest, "The bank account type is unavailable for this owner.");

        var ownerKind = owner is NaturalPerson ? BankAccountOwnerKind.NaturalPerson : BankAccountOwnerKind.Organisation;
        var eligibility = new BankAccountTypeEligibility(type.IsNaturalPersonBankAccountType, type.IsOrganisationBankAccountType);
        if (!eligibility.Allows(ownerKind))
            throw new CxException(CxHttpStatusCode.BadRequest, "The bank account type is unavailable for this owner.");
    }
}
