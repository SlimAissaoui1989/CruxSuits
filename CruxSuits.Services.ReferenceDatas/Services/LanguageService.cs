using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Domain;
using CruxSuits.Services.ReferenceDatas.Cache.Language;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class LanguageService : ILanguageService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILanguageCatalogOwner _languageCatalogOwner;

    public LanguageService(
        IReferenceDataUnitOfWork unitOfWork,
        IMapper mapper,
        ILanguageCatalogOwner languageCatalogOwner)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _languageCatalogOwner = languageCatalogOwner;
    }

    public async Task<List<LanguageResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var languages = await _languageCatalogOwner.GetAsync(cancellationToken);
        return languages.ToList();
    }

    public async Task<LanguageDetailsResponse> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var language = await _unitOfWork.Language.GetByIdOrDefaultAsync<LanguageDetailsResponse>(id, cancellationToken);
        if (language is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        return language;
    }

    public async Task<LanguageResponse> CreateAsync(LanguageRequest request, CancellationToken cancellationToken = default)
    {
        if (!LanguageFields.IsValidId(request.Id) || !LanguageFields.IsValidName(request.EnglishName)
            || !LanguageFields.IsValidName(request.NativeName))
            throw new CxException(CxHttpStatusCode.BadRequest, "Invalid language fields.");

        if (await _unitOfWork.Language.GetByIdOrDefaultAsync(request.Id, cancellationToken) is not null)
            throw new CxException(CxHttpStatusCode.Conflict, $"Language '{request.Id}' already exists.");

        var language = _mapper.Map<Language>(request);
        var createdLanguage = await _unitOfWork.Language.AddAsync(language, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var snapshot = await _languageCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _languageCatalogOwner.RefreshAsync(snapshot, cancellationToken);
        return _mapper.Map<LanguageResponse>(createdLanguage);
    }

    public async Task<LanguageResponse> UpdateAsync(
        string id,
        UpdateLanguageRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!LanguageFields.IsValidName(request.EnglishName) || !LanguageFields.IsValidName(request.NativeName))
            throw new CxException(CxHttpStatusCode.BadRequest, "Invalid language fields.");

        var language = await _unitOfWork.Language.GetByIdOrDefaultAsync(id, cancellationToken);
        if (language is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        _mapper.Map(request, language);
        var updatedLanguage = await _unitOfWork.Language.UpdateAsync(language, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var snapshot = await _languageCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _languageCatalogOwner.RefreshAsync(snapshot, cancellationToken);
        return _mapper.Map<LanguageResponse>(updatedLanguage);
    }

    public async Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        var language = await _unitOfWork.Language.GetByIdOrDefaultAsync(id, cancellationToken);
        if (language is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        await _unitOfWork.Language.RemoveAsync(language, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var snapshot = await _languageCatalogOwner.GetFromDataSourceAsync(cancellationToken);
        await _languageCatalogOwner.RefreshAsync(snapshot, cancellationToken);
    }
}
