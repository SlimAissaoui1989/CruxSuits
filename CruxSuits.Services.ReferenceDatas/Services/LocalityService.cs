using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using CruxSuits.Services.ReferenceDatas.Domain;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class LocalityService : ILocalityService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILocalityNameService _localityNameService;

    public LocalityService(IReferenceDataUnitOfWork unitOfWork, IMapper mapper, ILocalityNameService localityNameService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _localityNameService = localityNameService;
    }

    public Task<List<LocalitySuggestionResponse>> AutocompleteAsync(
        string query, string languageId, CancellationToken cancellationToken = default)
    {
        var search = query.Trim();
        return search.Length < 2
            ? Task.FromResult(new List<LocalitySuggestionResponse>())
            : _unitOfWork.Locality.AutocompleteAsync(search, languageId, cancellationToken);
    }

    public async Task<List<LocalityResponse>> GetAllAsync(
        string countryId, string areaCode, string languageId, CancellationToken cancellationToken = default)
    {
        var administrativeAreaId = await GetExistingAdministrativeAreaIdAsync(countryId, areaCode, cancellationToken);
        return await _unitOfWork.Locality.GetAllLocalizedAsync<LocalityResponse>(
            locality => locality.AdministrativeAreaId == administrativeAreaId,
            languageId,
            cancellationToken);
    }

    public async Task<LocalityDetailsResponse> GetByCodeAsync(
        string countryId, string areaCode, string localityCode, CancellationToken cancellationToken = default)
    {
        var repository = _unitOfWork.Locality;
        var administrativeAreaId = await GetExistingAdministrativeAreaIdAsync(countryId, areaCode, cancellationToken);
        var id = repository.BuildId(administrativeAreaId, localityCode);
        return await repository.GetByIdOrDefaultAsync<LocalityDetailsResponse>(id, cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default) =>
        await _unitOfWork.Locality.AnyAsync(Locality => Locality.Id == id, cancellationToken);

    public async Task<LocalityDetailsResponse> CreateAsync(
        string countryId, string areaCode, LocalityRequest request, CancellationToken cancellationToken = default)
    {
        if (!LocalityCodes.IsValid(request.Code))
            throw new CxException(CxHttpStatusCode.BadRequest, "Locality code must contain three or four uppercase ASCII letters.");

        var administrativeAreaId = await GetExistingAdministrativeAreaIdAsync(countryId, areaCode, cancellationToken);

        if (!LocalityCodes.FitsIdentifier(administrativeAreaId, request.Code))
            throw new CxException(CxHttpStatusCode.BadRequest,
                "The administrative area ID and locality code must form an ID of at most 11 characters.");

        var repository = _unitOfWork.Locality;
        var codeExistsIncludingDeleted = await repository.ExistsIncludingDeletedAsync(administrativeAreaId, request.Code, cancellationToken);
        if (codeExistsIncludingDeleted)
            throw new CxException(CxHttpStatusCode.Conflict, "Locality code is already reserved.");

        var locality = _mapper.Map<Locality>(request);
        locality.AdministrativeAreaId = administrativeAreaId;
        var created = await repository.AddAsync(locality, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<LocalityDetailsResponse>(created);
    }

    public async Task RemoveAsync(string countryId, string areaCode, string localityCode, CancellationToken cancellationToken = default)
    {
        var repository = _unitOfWork.Locality;
        var administrativeAreaId = await GetExistingAdministrativeAreaIdAsync(countryId, areaCode, cancellationToken);
        var id = repository.BuildId(administrativeAreaId, localityCode);
        var locality = await repository.GetByIdOrDefaultAsync(id, cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);

        await StageRemovalAsync(locality, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveByAdministrativeAreaIdAsync(string administrativeAreaId, CancellationToken cancellationToken = default)
    {
        var localities = await _unitOfWork.Locality.GetAllAsync(
            locality => locality.AdministrativeAreaId == administrativeAreaId && !locality.IsDeleted,
            cancellationToken);

        foreach (var locality in localities)
            await StageRemovalAsync(locality, cancellationToken);
    }

    private async Task StageRemovalAsync(Locality locality, CancellationToken cancellationToken)
    {
        await _localityNameService.RemoveByLocalityIdAsync(locality.Id, cancellationToken);
        await _unitOfWork.Locality.RemoveAsync(locality, cancellationToken);
    }

    private async Task<string> GetExistingAdministrativeAreaIdAsync(string countryId, string areaCode, CancellationToken cancellationToken)
    {
        var id = _unitOfWork.AdministrativeArea.BuildId(countryId, areaCode);
        if (await _unitOfWork.AdministrativeArea.GetByIdOrDefaultAsync(id, cancellationToken) is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        return id;
    }
}
