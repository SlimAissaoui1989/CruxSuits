using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

namespace CruxSuits.Services.Persons.Services;

public sealed class BankAccountTypeNameService(
    IPersonUnitOfWork unitOfWork,
    IMapper mapper,
    IReferenceDatasClient referenceData) : IBankAccountTypeNameService
{
    public async Task<List<BankAccountTypeNameResponse>> GetAllAsync(int bankAccountTypeId, CancellationToken cancellationToken = default)
    {
        await EnsureTypeExistsAsync(bankAccountTypeId, cancellationToken);
        return await unitOfWork.BankAccountTypeName.GetAllAsync<BankAccountTypeNameResponse>(
            name => name.BankAccountTypeId == bankAccountTypeId, cancellationToken);
    }

    public async Task<BankAccountTypeNameResponse> GetByIdAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken = default) =>
        await unitOfWork.BankAccountTypeName.GetFirstOrDefaultAsync<BankAccountTypeNameResponse>(
            name => name.BankAccountTypeId == bankAccountTypeId && name.LanguageId == languageId, cancellationToken)
        ?? throw new CxException(CxHttpStatusCode.NotFound);

    public async Task<BankAccountTypeNameResponse> CreateAsync(
        int bankAccountTypeId, BankAccountTypeNameRequest request, CancellationToken cancellationToken = default)
    {
        ValidateName(request.Name);
        await EnsureTypeExistsAsync(bankAccountTypeId, cancellationToken);
        var languages = await referenceData.GetLanguagesAsync(cancellationToken);
        if (languages is null || !languages.Any(language => language.Id == request.LanguageId))
            throw new CxException(CxHttpStatusCode.BadRequest, "Unsupported language.");

        var existing = await FindNameAsync(bankAccountTypeId, request.LanguageId, cancellationToken);
        if (existing is not null)
            throw new CxException(CxHttpStatusCode.Conflict, "The bank account type already has a name for this language.");

        var entity = mapper.Map<BankAccountTypeName>(request);
        entity.BankAccountTypeId = bankAccountTypeId;
        var created = await unitOfWork.BankAccountTypeName.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<BankAccountTypeNameResponse>(created);
    }

    public async Task UpdateAsync(
        int bankAccountTypeId, string languageId, UpdateBankAccountTypeNameRequest request, CancellationToken cancellationToken = default)
    {
        var name = await GetExistingNameAsync(bankAccountTypeId, languageId, cancellationToken);
        ValidateName(request.Name);
        mapper.Map(request, name);
        await unitOfWork.BankAccountTypeName.UpdateAsync(name, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken = default)
    {
        var name = await GetExistingNameAsync(bankAccountTypeId, languageId, cancellationToken);
        await unitOfWork.BankAccountTypeName.RemoveAsync(name, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<BankAccountTypeName?> FindNameAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken) =>
        await unitOfWork.BankAccountTypeName.GetFirstOrDefaultAsync(
            name => name.BankAccountTypeId == bankAccountTypeId && name.LanguageId == languageId, cancellationToken);

    private async Task<BankAccountTypeName> GetExistingNameAsync(int bankAccountTypeId, string languageId, CancellationToken cancellationToken) =>
        await FindNameAsync(bankAccountTypeId, languageId, cancellationToken) ?? throw new CxException(CxHttpStatusCode.NotFound);

    private async Task EnsureTypeExistsAsync(int bankAccountTypeId, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.BankAccountType.GetByIdOrDefaultAsync(bankAccountTypeId, cancellationToken);
        if (type is null || type.IsDeleted)
            throw new CxException(CxHttpStatusCode.NotFound);
    }

    private static void ValidateName(string? name)
    {
        if (!BankAccountTypeNameRule.IsValid(name))
            throw new CxException(CxHttpStatusCode.BadRequest, "A name of at most 250 characters is required.");
    }
}
