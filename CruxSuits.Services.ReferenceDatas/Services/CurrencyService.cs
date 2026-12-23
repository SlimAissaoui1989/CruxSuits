using CruxIT.Library;
using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Services.ReferenceDatas.Domain;

namespace CruxSuits.Services.ReferenceDatas.Services;

public sealed class CurrencyService : ICurrencyService
{
    private readonly IReferenceDataUnitOfWork _unitOfWork;
    private readonly IMapper? _mapper;
    private readonly ICurrencyNameService _currencyNameService;

    public CurrencyService(IReferenceDataUnitOfWork unitOfWork, IMapper mapper, ICurrencyNameService currencyNameService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _currencyNameService = currencyNameService;
    }

    public Task<List<CurrencyResponse>> GetAllAsync(string languageId, CancellationToken cancellationToken = default) =>
        _unitOfWork.Currency.GetAllLocalizedAsync<CurrencyResponse>(languageId, cancellationToken);

    public async Task<CurrencyDetailsResponse> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currency.GetByIdOrDefaultAsync<CurrencyDetailsResponse>(id, cancellationToken);
        if (currency is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        return currency;
    }

    public async Task<CurrencyResponse> CreateAsync(CurrencyRequest request, CancellationToken cancellationToken = default)
    {
        if (!CurrencyFields.IsValidId(request.Id) || !CurrencyFields.IsValidNumericCode(request.NumericCode)
            || !CurrencyFields.IsValidSymbol(request.Symbol) || !CurrencyFields.IsValidSeparator(request.DecimalSeparator))
            throw new CxException(CxHttpStatusCode.BadRequest, "Invalid currency fields.");

        if (await _unitOfWork.Currency.GetByIdOrDefaultAsync(request.Id, cancellationToken) is not null)
            throw new CxException(CxHttpStatusCode.Conflict, $"Currency '{request.Id}' already exists.");

        var currency = Mapper.Map<Currency>(request);

        if (await _unitOfWork.Currency.IsNumericCodeAssignedToAnotherCurrencyAsync(
            currency.Id, currency.NumericCode, cancellationToken))
            throw new CxException(CxHttpStatusCode.Conflict,
                $"NumericCode '{currency.NumericCode}' is already assigned to another currency.");

        var createdCurrency = await _unitOfWork.Currency.AddAsync(currency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<CurrencyResponse>(createdCurrency);
    }

    public async Task<CurrencyDetailsResponse> UpdateAsync(
        string id,
        UpdateCurrencyRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!CurrencyFields.IsValidNumericCode(request.NumericCode)
            || !CurrencyFields.IsValidSymbol(request.Symbol) || !CurrencyFields.IsValidSeparator(request.DecimalSeparator))
            throw new CxException(CxHttpStatusCode.BadRequest, "Invalid currency fields.");

        var existingCurrency = await _unitOfWork.Currency.GetByIdOrDefaultAsync(id, cancellationToken);
        if (existingCurrency is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        if (await _unitOfWork.Currency.IsNumericCodeAssignedToAnotherCurrencyAsync(
            id, request.NumericCode, cancellationToken))
            throw new CxException(CxHttpStatusCode.Conflict,
                $"NumericCode '{request.NumericCode}' is already assigned to another currency.");

        Mapper.Map(request, existingCurrency);
        var updatedCurrency = await _unitOfWork.Currency.UpdateAsync(existingCurrency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Mapper.Map<CurrencyDetailsResponse>(updatedCurrency);
    }

    public async Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currency.GetByIdOrDefaultAsync(id, cancellationToken);
        if (currency is null)
            throw new CxException(CxHttpStatusCode.NotFound);

        await _currencyNameService.RemoveByCurrencyIdAsync(currency.Id, cancellationToken);

        await _unitOfWork.Currency.RemoveAsync(currency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private IMapper Mapper => _mapper ?? throw new InvalidOperationException(
        "An AutoMapper instance is required for currency create and update operations.");
}
