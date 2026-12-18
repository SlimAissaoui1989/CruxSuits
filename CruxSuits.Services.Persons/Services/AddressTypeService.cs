using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.Persons.AddressType;

namespace CruxSuits.Services.Persons.Services;

public sealed class AddressTypeService(IPersonUnitOfWork unitOfWork, IMapper mapper) : IAddressTypeService
{
    public async Task<List<AddressTypeResponse>> GetAllAsync(string? personBaseType, string languageId, CancellationToken cancellationToken = default)
    {
        Expression<Func<AddressType, bool>>? filter = personBaseType?.ToLowerInvariant() switch
        {
            null or "" => null,
            "persons" => type => type.IsNaturalPersonAddressType,
            "organisations" => type => type.IsOrganisationAddressType,
            _ => throw new CxException(CxHttpStatusCode.BadRequest, "Unsupported person base type.")
        };

        return await unitOfWork.AddressType.GetAllLocalizedAsync<AddressTypeResponse>(filter, languageId, cancellationToken);
    }

    public async Task<AddressTypeResponse> GetByIdAsync(int id, string languageId, CancellationToken cancellationToken = default)
    {
        var type = await unitOfWork.AddressType.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(id, languageId, cancellationToken);
        return type ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    public async Task<AddressTypeResponse> CreateAsync(AddressTypeRequest request, CancellationToken cancellationToken = default)
    {
        ValidateAvailability(request);

        var type = mapper.Map<AddressType>(request);
        var created = await unitOfWork.AddressType.AddAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return mapper.Map<AddressTypeResponse>(created);
    }

    public async Task UpdateAsync(int id, UpdateAddressTypeRequest request, CancellationToken cancellationToken = default)
    {
        var type = await GetExistingTypeAsync(id, cancellationToken);
        ValidateAvailability(request);

        mapper.Map(request, type);
        await unitOfWork.AddressType.UpdateAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        var type = await GetExistingTypeAsync(id, cancellationToken);
        await unitOfWork.AddressType.RemoveAsync(type, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<AddressType> GetExistingTypeAsync(int id, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.AddressType.GetByIdOrDefaultAsync(id, cancellationToken);
        if (type is null || type.IsDeleted)
            throw new CxException(CxHttpStatusCode.NotFound);

        return type;
    }

    private static void ValidateAvailability(AddressTypeRequest request)
    {
        var eligibility = new AddressTypeEligibility(request.IsNaturalPersonAddressType, request.IsOrganisationAddressType);
        if (!eligibility.AllowsAnyOwner)
            throw new CxException(CxHttpStatusCode.BadRequest, "An address type must be available for at least one owner type.");
    }
}
