using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;

namespace CruxSuits.Services.Persons.Services;

public sealed class BankAccountTypeService(IPersonUnitOfWork unitOfWork, IMapper mapper) : IBankAccountTypeService
{
    public async Task<List<BankAccountTypeResponse>> GetAllAsync(string? personBaseType, string languageId, CancellationToken cancellationToken = default)
    {
        Expression<Func<BankAccountType, bool>>? filter = personBaseType?.ToLowerInvariant() switch
        {
            null or "" => null,
            "persons" => type => type.IsNaturalPersonBankAccountType,
            "organisations" => type => type.IsOrganisationBankAccountType,
            _ => throw new CxException(CxHttpStatusCode.BadRequest, "Unsupported person base type.")
        };

        return await unitOfWork.BankAccountType.GetAllLocalizedAsync<BankAccountTypeResponse>(filter, languageId, cancellationToken);
    }

    public async Task<BankAccountTypeResponse> GetByIdAsync(int id, string languageId, CancellationToken cancellationToken = default) =>
        await unitOfWork.BankAccountType.GetByIdOrDefaultLocalizedAsync<BankAccountTypeResponse>(id, languageId, cancellationToken)
        ?? throw new CxException(CxHttpStatusCode.NotFound);

    public async Task<BankAccountTypeResponse> CreateAsync(BankAccountTypeRequest request, CancellationToken cancellationToken = default)
    {
        ValidateAvailability(request);
        var type = mapper.Map<BankAccountType>(request);
        var created = await unitOfWork.BankAccountType.AddAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<BankAccountTypeResponse>(created);
    }

    public async Task UpdateAsync(int id, BankAccountTypeRequest request, CancellationToken cancellationToken = default)
    {
        var type = await GetExistingTypeAsync(id, cancellationToken);
        ValidateAvailability(request);
        mapper.Map(request, type);
        await unitOfWork.BankAccountType.UpdateAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var type = await GetExistingTypeAsync(id, cancellationToken);
        await unitOfWork.BankAccountType.RemoveAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<BankAccountType> GetExistingTypeAsync(int id, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.BankAccountType.GetByIdOrDefaultAsync(id, cancellationToken);
        if (type is null || type.IsDeleted)
            throw new CxException(CxHttpStatusCode.NotFound);
        return type;
    }

    private static void ValidateAvailability(BankAccountTypeRequest request)
    {
        var eligibility = new BankAccountTypeEligibility(request.IsNaturalPersonBankAccountType, request.IsOrganisationBankAccountType);
        if (!eligibility.AllowsAnyOwner)
            throw new CxException(CxHttpStatusCode.BadRequest, "A bank account type must be available for at least one owner type.");
    }
}
