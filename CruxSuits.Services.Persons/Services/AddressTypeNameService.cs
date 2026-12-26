using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;

namespace CruxSuits.Services.Persons.Services;

public sealed class AddressTypeNameService(
    IPersonUnitOfWork unitOfWork,
    IMapper mapper,
    IReferenceDatasClient referenceData) : IAddressTypeNameService
{
    public async Task<List<AddressTypeNameResponse>> GetAllAsync(int addressTypeId, CancellationToken cancellationToken = default)
    {
        await EnsureTypeExistsAsync(addressTypeId, cancellationToken);
        return await unitOfWork.AddressTypeName.GetAllAsync<AddressTypeNameResponse>(
            name => name.AddressTypeId == addressTypeId, cancellationToken);
    }

    public async Task<AddressTypeNameResponse> GetByIdAsync(int addressTypeId, string languageId, CancellationToken cancellationToken = default)
        => await unitOfWork.AddressTypeName.GetFirstOrDefaultAsync<AddressTypeNameResponse>(
            name => name.AddressTypeId == addressTypeId && name.LanguageId == languageId,
            cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);
    public async Task<AddressTypeNameResponse> CreateAsync(
        int addressTypeId, AddressTypeNameRequest request, CancellationToken cancellationToken = default)
    {
        ValidateName(request.Name);
        await EnsureTypeExistsAsync(addressTypeId, cancellationToken);
        var languages = await referenceData.GetLanguagesAsync(cancellationToken);
        if (languages is null || !languages.Any(language => language.Id == request.LanguageId))
            throw new CxException(CxHttpStatusCode.BadRequest, "Unsupported language.");

        var existing = await FindNameAsync(addressTypeId, request.LanguageId, cancellationToken);
        if (existing is not null)
            throw new CxException(CxHttpStatusCode.Conflict, "The address type already has a name for this language.");

        var entity = mapper.Map<AddressTypeName>(request);
        entity.AddressTypeId = addressTypeId;
        var created = await unitOfWork.AddressTypeName.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AddressTypeNameResponse>(created);
    }

    public async Task UpdateAsync(
        int addressTypeId, string languageId, UpdateAddressTypeNameRequest request, CancellationToken cancellationToken = default)
    {
        var name = await GetExistingNameAsync(addressTypeId, languageId, cancellationToken);
        ValidateName(request.Name);
        mapper.Map(request, name);
        await unitOfWork.AddressTypeName.UpdateAsync(name, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(int addressTypeId, string languageId, CancellationToken cancellationToken = default)
    {
        var name = await GetExistingNameAsync(addressTypeId, languageId, cancellationToken);
        await unitOfWork.AddressTypeName.RemoveAsync(name, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<AddressTypeName?> FindNameAsync(int addressTypeId, string languageId, CancellationToken cancellationToken) =>
        await unitOfWork.AddressTypeName.GetFirstOrDefaultAsync(
            name => name.AddressTypeId == addressTypeId && name.LanguageId == languageId,
            cancellationToken);

    private async Task<AddressTypeName> GetExistingNameAsync(int addressTypeId, string languageId, CancellationToken cancellationToken) =>
        await FindNameAsync(addressTypeId, languageId, cancellationToken) ?? throw new CxException(CxHttpStatusCode.NotFound);

    private async Task EnsureTypeExistsAsync(int addressTypeId, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.AddressType.GetByIdOrDefaultAsync(addressTypeId, cancellationToken);
        if (type is null || type.IsDeleted)
            throw new CxException(CxHttpStatusCode.NotFound);
    }

    private static void ValidateName(string? name)
    {
        if (!AddressTypeNameRule.IsAllowed(name))
            throw new CxException(CxHttpStatusCode.BadRequest, "A name of at most 250 characters is required.");
    }
}
