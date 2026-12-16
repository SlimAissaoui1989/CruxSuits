using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using CruxSuits.Services.ReferenceDatas.Domain;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class AdministrativeAreaService : IAdministrativeAreaService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILocalityService _localityService;

    public AdministrativeAreaService(IReferenceDataUnitOfWork unitOfWork, IMapper mapper, ILocalityService localityService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _localityService = localityService;
    }

    public async Task<List<AdministrativeAreaResponse>> GetAllAsync(
        string countryId, string languageId, CancellationToken cancellationToken = default)
    {
        await EnsureCountryExistsAsync(countryId, cancellationToken);
        return await _unitOfWork.AdministrativeArea.GetAllLocalizedAsync<AdministrativeAreaResponse>(
            area => area.CountryId == countryId,
            languageId,
            cancellationToken);
    }

    public async Task<AdministrativeAreaDetailsResponse> GetByCodeAsync(
        string countryId, string areaCode, CancellationToken cancellationToken = default)
    {
        var repository = _unitOfWork.AdministrativeArea;
        var id = repository.BuildId(countryId, areaCode);
        return await repository.GetByIdOrDefaultAsync<AdministrativeAreaDetailsResponse>(id, cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken cancellationToken = default) =>
        await _unitOfWork.AdministrativeArea.AnyAsync(area => area.Id == id, cancellationToken);

    public async Task<AdministrativeAreaDetailsResponse> CreateAsync(
        string countryId, AdministrativeAreaRequest request, CancellationToken cancellationToken = default)
    {
        if (!AdministrativeAreaCodes.IsValid(request.Code))
            throw new CxException(CxHttpStatusCode.BadRequest, "Administrative area code must contain two or three uppercase ASCII letters.");

        await EnsureCountryExistsAsync(countryId, cancellationToken);

        var repository = _unitOfWork.AdministrativeArea;
        if (await repository.ExistsIncludingDeletedAsync(countryId, request.Code, cancellationToken))
            throw new CxException(CxHttpStatusCode.Conflict);

        var area = _mapper.Map<AdministrativeArea>(request);
        area.CountryId = countryId;
        var created = await repository.AddAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<AdministrativeAreaDetailsResponse>(created);
    }

    public async Task RemoveAsync(string countryId, string areaCode, CancellationToken cancellationToken = default)
    {
        var repository = _unitOfWork.AdministrativeArea;
        var id = repository.BuildId(countryId, areaCode);
        var area = await repository.GetByIdOrDefaultAsync(id, cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);

        await RemoveAsync(area, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveByCountryIdAsync(string countryId, CancellationToken cancellationToken = default)
    {
        var areas = await _unitOfWork.AdministrativeArea.GetAllAsync(
            area => area.CountryId == countryId && !area.IsDeleted,
            cancellationToken);
        foreach (var area in areas)
            await RemoveAsync(area, cancellationToken);
    }

    private async Task RemoveAsync(AdministrativeArea area, CancellationToken cancellationToken)
    {
        await _localityService.RemoveByAdministrativeAreaIdAsync(area.Id, cancellationToken);
        await _unitOfWork.AdministrativeArea.RemoveAsync(area, cancellationToken);
    }

    private async Task EnsureCountryExistsAsync(string countryId, CancellationToken cancellationToken)
    {
        if (await _unitOfWork.Country.GetByIdOrDefaultAsync(countryId, cancellationToken) is null)
            throw new CxException(CxHttpStatusCode.NotFound);
    }
}
