using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Cache.CountryName;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class CountryNameService : ICountryNameService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICountryNameCatalogOwner _countryNameCatalogOwner;

    public CountryNameService(IReferenceDataUnitOfWork unitOfWork, IMapper mapper, ICountryNameCatalogOwner countryNameCatalogOwner)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _countryNameCatalogOwner = countryNameCatalogOwner;
    }

    public async Task<List<CountryNameResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var countryNames = await _countryNameCatalogOwner.GetAsync(cancellationToken);
        return countryNames.ToList();
    }

    public async Task<List<CountryNameResponse>> GetAllAsync(string countryId, CancellationToken cancellationToken = default)
    {
        await EnsureCountryExistsAsync(countryId, cancellationToken);
        var countryNames = await _countryNameCatalogOwner.GetAsync(cancellationToken);
        return countryNames
            .Where(countryName => string.Equals(countryName.CountryId, countryId, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<CountryNameResponse> GetByLanguageAsync(
        string countryId,
        string languageId,
        CancellationToken cancellationToken = default)
    {
        await EnsureCountryExistsAsync(countryId, cancellationToken);

        var names = await _unitOfWork.CountryName.GetAllAsync<CountryNameResponse>(
            name => name.CountryId == countryId && name.LanguageId == languageId,
            cancellationToken);
        return names.SingleOrDefault() ?? throw new CxException(CxHttpStatusCode.NotFound);
    }

    public async Task<CountryNameResponse> CreateAsync(
        string countryId,
        CountryNameRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCountryExistsAsync(countryId, cancellationToken);
        await EnsureLanguageExistsAsync(request.LanguageId, cancellationToken);

        var existingName = await _unitOfWork.CountryName.GetFirstOrDefaultAsync(
            name => name.CountryId == countryId && name.LanguageId == request.LanguageId,
            cancellationToken);
        if (existingName is not null)
            throw new CxException(CxHttpStatusCode.Conflict,
                $"A country name already exists for country '{countryId}' and language '{request.LanguageId}'.");

        var countryName = _mapper.Map<CountryName>(request);
        countryName.CountryId = countryId;

        var createdCountryName = await _unitOfWork.CountryName.AddAsync(countryName, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        IEnumerable<CountryNameResponse> countryNames = await _countryNameCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _countryNameCatalogOwner.RefreshAsync(countryNames, cancellationToken);

        return _mapper.Map<CountryNameResponse>(createdCountryName);
    }

    public async Task<CountryNameResponse> UpdateAsync(
        string countryId,
        string languageId,
        CountryNameUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var countryName = await _unitOfWork.CountryName.GetFirstOrDefaultAsync(
            name => name.CountryId == countryId && name.LanguageId == languageId,
            cancellationToken);
        if (countryName is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        _mapper.Map(request, countryName);
        var updatedCountryName = await _unitOfWork.CountryName.UpdateAsync(countryName, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        IEnumerable<CountryNameResponse> countryNames = await _countryNameCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _countryNameCatalogOwner.RefreshAsync(countryNames, cancellationToken);

        return _mapper.Map<CountryNameResponse>(updatedCountryName);
    }

    public async Task RemoveAsync(
        string countryId,
        string languageId,
        CancellationToken cancellationToken = default)
    {
        var countryName = await _unitOfWork.CountryName.GetFirstOrDefaultAsync(
            name => name.CountryId == countryId && name.LanguageId == languageId,
            cancellationToken)
            ?? throw new CxException(CxHttpStatusCode.NotFound);

        await StageRemovalAsync(countryName, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        IEnumerable<CountryNameResponse> countryNames = await _countryNameCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _countryNameCatalogOwner.RefreshAsync(countryNames, cancellationToken);
    }

    private async Task StageRemovalAsync(CountryName countryName, CancellationToken cancellationToken = default)
    {
        await _unitOfWork.CountryName.RemoveAsync(countryName, cancellationToken);
    }

    public async Task RemoveByCountryIdAsync(string countryId, CancellationToken cancellationToken = default)
    {
        var countryNames = await _unitOfWork.CountryName.GetAllAsync(countryName => countryName.CountryId == countryId, cancellationToken);

        foreach (var countryName in countryNames)
            await StageRemovalAsync(countryName, cancellationToken);
    }

    public async Task RemoveByLanguageIdAsync(string languageId, CancellationToken cancellationToken = default)
    {
        var countryNames = await _unitOfWork.CountryName.GetAllAsync(countryName => countryName.LanguageId == languageId, cancellationToken);

        foreach (var countryName in countryNames)
            await StageRemovalAsync(countryName, cancellationToken);
    }

    private async Task EnsureCountryExistsAsync(string countryId, CancellationToken cancellationToken)
    {
        var country = await _unitOfWork.Country.GetByIdOrDefaultAsync<CountryDetailsResponse>(countryId, cancellationToken);
        if (country is null)
            throw new CxException(CxHttpStatusCode.NotFound);
    }

    private async Task EnsureLanguageExistsAsync(string languageId, CancellationToken cancellationToken)
    {
        var language = await _unitOfWork.Language.GetByIdOrDefaultAsync(languageId, cancellationToken);
        if (language is null)
            throw new CxException(CxHttpStatusCode.BadRequest);
    }
}
