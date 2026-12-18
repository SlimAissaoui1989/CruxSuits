using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Domain;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.Address;

namespace CruxSuits.Services.Persons.Services;

public sealed class AddressService(IPersonUnitOfWork unitOfWork, IMapper mapper, IReferenceDatasClient referenceDatas) : IAddressService
{
    public async Task<List<AddressResponse>> GetAllAsync(string personBaseType, Guid personBaseId, string languageId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var addresses = await unitOfWork.Address.GetAllForOwnerAsync<AddressResponse>(
            personBaseId, cancellationToken);

        return await WithLocalityNamesAsync(addresses, languageId, cancellationToken);
    }

    public async Task<AddressResponse> GetByIdAsync(string personBaseType, Guid personBaseId, int addressId, string languageId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var address = await GetOwnedAddressAsync(personBaseId, addressId, cancellationToken);
        return await WithLocalityNameAsync(mapper.Map<AddressResponse>(address), languageId, cancellationToken);
    }

    public async Task<AddressResponse> CreateAsync(string personBaseType, Guid personBaseId, AddressRequest request, string languageId, CancellationToken cancellationToken)
    {
        var owner = await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        await ValidateReferencesAsync(owner, request, cancellationToken);

        var address = mapper.Map<Address>(request);
        address.PersonBaseId = owner.Id;
        var response = await WithLocalityNameAsync(mapper.Map<AddressResponse>(address), languageId, cancellationToken);
        var created = await unitOfWork.Address.AddAsync(address, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return response with { Id = created.Id };
    }

    public async Task UpdateAsync(string personBaseType, Guid personBaseId, int addressId, UpdateAddressRequest request, CancellationToken cancellationToken)
    {
        var owner = await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var address = await GetOwnedAddressAsync(owner.Id, addressId, cancellationToken);
        await ValidateReferencesAsync(owner, request, cancellationToken);

        mapper.Map(request, address);
        await unitOfWork.Address.UpdateAsync(address, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string personBaseType, Guid personBaseId, int addressId, CancellationToken cancellationToken)
    {
        await GetOwnerAsync(personBaseType, personBaseId, cancellationToken);
        var address = await GetOwnedAddressAsync(personBaseId, addressId, cancellationToken);
        await unitOfWork.Address.RemoveAsync(address, cancellationToken);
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

    private async Task<Address> GetOwnedAddressAsync(Guid ownerId, int addressId, CancellationToken cancellationToken)
    {
        var address = await unitOfWork.Address.GetByIdOrDefaultAsync(addressId, cancellationToken);
        if (address is null || !AddressOwnership.BelongsTo(address.PersonBaseId, ownerId))
            throw new CxException(CxHttpStatusCode.NotFound);

        return address;
    }

    private async Task ValidateReferencesAsync(PersonBase owner, AddressRequest request, CancellationToken cancellationToken)
    {
        var type = await unitOfWork.AddressType.GetByIdOrDefaultAsync(request.AddressTypeId, cancellationToken);
        var eligibility = type is null || type.IsDeleted
            ? default
            : new AddressTypeEligibility(type.IsNaturalPersonAddressType, type.IsOrganisationAddressType);
        var ownerKind = owner is NaturalPerson ? AddressOwnerKind.NaturalPerson : AddressOwnerKind.Organisation;
        if (!eligibility.Allows(ownerKind))
            throw new CxException(CxHttpStatusCode.BadRequest, "The address type is unavailable for this owner.");

        if (!await referenceDatas.LocalityExistsAsync(request.LocalityId, cancellationToken))
            throw new CxException(CxHttpStatusCode.BadRequest, $"Locality '{request.LocalityId}' does not exist.");
    }

    private async Task<AddressResponse> WithLocalityNameAsync(AddressResponse response, string languageId, CancellationToken cancellationToken) =>
        response with { LocalityName = await referenceDatas.GetLocalityNameAsync(response.LocalityId, languageId, cancellationToken) };

    private async Task<List<AddressResponse>> WithLocalityNamesAsync(
        List<AddressResponse> addresses, string languageId, CancellationToken cancellationToken)
    {
        var names = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var results = new List<AddressResponse>(addresses.Count);
        foreach (var address in addresses)
        {
            if (!names.TryGetValue(address.LocalityId, out var name))
            {
                name = await referenceDatas.GetLocalityNameAsync(address.LocalityId, languageId, cancellationToken);
                names.Add(address.LocalityId, name);
            }

            results.Add(address with { LocalityName = name });
        }

        return results;
    }
}
