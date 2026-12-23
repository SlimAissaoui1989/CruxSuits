using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Domain;
using CruxSuits.Services.ReferenceDatas.Cache.Language;
using CruxSuits.Services.ReferenceDatas.Cache.CountryName;
using CruxSuits.Services.Shared.Messaging.Events;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class LanguageService : ILanguageService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILanguageCatalogOwner _languageCatalogOwner;
    private readonly ICountryNameCatalogOwner _countryNameCatalogOwner;
    private readonly ICountryNameService _countryNameService;
    private readonly IAdministrativeAreaNameService _administrativeAreaNameService;
    private readonly ILocalityNameService _localityNameService;
    private readonly ICurrencyNameService _currencyNameService;

    public LanguageService(
        IReferenceDataUnitOfWork unitOfWork,
        IMapper mapper,
        ILanguageCatalogOwner languageCatalogOwner,
        ICountryNameCatalogOwner countryNameCatalogOwner,
        ICountryNameService countryNameService,
        IAdministrativeAreaNameService administrativeAreaNameService,
        ILocalityNameService localityNameService,
        ICurrencyNameService currencyNameService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _languageCatalogOwner = languageCatalogOwner;
        _countryNameCatalogOwner = countryNameCatalogOwner;
        _countryNameService = countryNameService;
        _administrativeAreaNameService = administrativeAreaNameService;
        _localityNameService = localityNameService;
        _currencyNameService = currencyNameService;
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

        await RefreshLanguageCatalog();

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

        await RefreshLanguageCatalog();

        return _mapper.Map<LanguageResponse>(updatedLanguage);
    }

    public async Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        var language = await _unitOfWork.Language.GetByIdOrDefaultAsync(id, cancellationToken);
        if (language is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        await _countryNameService.RemoveByLanguageIdAsync(language.Id, cancellationToken);
        await _administrativeAreaNameService.RemoveByLanguageIdAsync(language.Id, cancellationToken);
        await _localityNameService.RemoveByLanguageIdAsync(language.Id, cancellationToken);
        await _currencyNameService.RemoveByLanguageIdAsync(language.Id, cancellationToken);

        await _unitOfWork.Language.RemoveAsync(language, cancellationToken);
        await EnqueueLanguageDeletedAsync(language.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await RefreshAfterRemoving();
    }

    private async Task RefreshAfterRemoving()
    {
        await RefreshLanguageCatalog();
        await RefreshCountryNameCatalog();
    }

    private async Task RefreshLanguageCatalog()
    {
        var snapshot = await _languageCatalogOwner.GetFromDataSourceAsync(CancellationToken.None);
        await _languageCatalogOwner.RefreshAsync(snapshot, CancellationToken.None);
    }

    private async Task RefreshCountryNameCatalog()
    {
        var snapshot = await _countryNameCatalogOwner.GetFromDataSourceAsync(CancellationToken.None);
        await _countryNameCatalogOwner.RefreshAsync(snapshot, CancellationToken.None);
    }

    private Task EnqueueLanguageDeletedAsync(string languageId, CancellationToken cancellationToken)
    {
        var notification = new LanguageDeleted(Guid.NewGuid(), languageId, DateTimeOffset.UtcNow);
        return _unitOfWork.OutboxMessage.EnqueueAsync(
            notification.EventId,
            LanguageDeleted.ExchangeName,
            notification,
            notification.DeletedAtUtc,
            cancellationToken);
    }
}
