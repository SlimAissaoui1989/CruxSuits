using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.ReferenceDatas.Services;
using CruxSuits.Services.ReferenceDatas.Cache.CountryName;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Moq;
using System.Linq.Expressions;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Services;

public sealed class CountryNameServiceTests
{
    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_ReturnsCatalogAcrossCountries()
    {
        var context = CreateContext("US");
        var names = new List<CountryNameResponse>
        {
            new() { CountryId = "US", LanguageId = "en", Name = "United States" },
            new() { CountryId = "TN", LanguageId = "fr", Name = "Tunisie" }
        };
        context.CountryNameCatalogOwner.Setup(owner => owner.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<CountryNameResponse>)names);

        var result = await context.Service.GetAllAsync(Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(names, result);
        context.CountryNameCatalogOwner.Verify(owner => owner.GetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Failure case: verifies GetAllAsync throws not found when country does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task GetAllAsync_WhenCountryDoesNotExist_ThrowsNotFound()
    {
        const string countryId = "XX";
        var context = CreateContext(countryId, countryExists: false);

        await Assert.ThrowsAsync<CxException>(() => context.Service.GetAllAsync(countryId, Xunit.TestContext.Current.CancellationToken));

        context.CountryNameCatalogOwner.Verify(owner => owner.GetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // Success case: verifies GetAllAsync returns empty list when country has no translations;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAllAsync_WhenCountryHasNoTranslations_ReturnsEmptyList()
    {
        const string countryId = "QX";
        var context = CreateContext(countryId);
        context.CountryNameCatalogOwner.Setup(owner => owner.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var result = await context.Service.GetAllAsync(countryId, Xunit.TestContext.Current.CancellationToken);

        Assert.Empty(result);
        context.CountryNameCatalogOwner.Verify(owner => owner.GetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Success case: verifies GetAllAsync returns all translations for that country when country has translations;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAllAsync_WhenCountryHasTranslations_ReturnsAllTranslationsForThatCountry()
    {
        const string countryId = "US";
        var expectedNames = new List<CountryNameResponse>
        {
            new() { CountryId = countryId, LanguageId = "en", Name = "United States", Nationality = "American" },
            new() { CountryId = countryId, LanguageId = "fr", Name = "États-Unis", Nationality = "Américaine" },
            new() { CountryId = countryId, LanguageId = "ar", Name = "الولايات المتحدة", Nationality = "أمريكي" },
            new() { CountryId = "CA", LanguageId = "en", Name = "Canada", Nationality = "Canadian" }
        };

        var context = CreateContext(countryId);
        context.CountryNameCatalogOwner.Setup(owner => owner.GetAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync((IEnumerable<CountryNameResponse>)expectedNames);

        var result = await context.Service.GetAllAsync(countryId, Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(expectedNames.Take(3), result);
        Assert.Collection(
            result,
            name => Assert.Equal(("en", "United States", "American"),
                (name.LanguageId, name.Name, name.Nationality)),
            name => Assert.Equal(("fr", "États-Unis", "Américaine"),
                (name.LanguageId, name.Name, name.Nationality)),
            name => Assert.Equal(("ar", "الولايات المتحدة", "أمريكي"),
                (name.LanguageId, name.Name, name.Nationality)));

        context.CountryNameCatalogOwner.Verify(owner => owner.GetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region GetByLanguageAsync

    // Success case: verifies GetByLanguageAsync returns that country name when translation exists;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetByLanguageAsync_WhenTranslationExists_ReturnsThatCountryName()
    {
        const string countryId = "US";
        const string languageId = "fr";
        var expectedName = new CountryNameResponse
        {
            LanguageId = languageId,
            LanguageName = "French",
            Name = "États-Unis",
            Nationality = "Américaine"
        };

        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetAllAsync<CountryNameResponse>(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Expression<Func<CountryName, bool>> predicate, CancellationToken _) =>
                predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = languageId })
                    ? [expectedName]
                    : []);

        var result = await context.Service.GetByLanguageAsync(countryId, languageId, Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(expectedName, result);
        context.CountryNameRepository.Verify(repository => repository.GetAllAsync<CountryNameResponse>(
            It.Is<Expression<Func<CountryName, bool>>>(predicate =>
                predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = "en" })
                && !predicate.Compile()(new CountryName { CountryId = "CA", LanguageId = languageId })),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    // Failure case: verifies GetByLanguageAsync throws not found when translation does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task GetByLanguageAsync_WhenTranslationDoesNotExist_ThrowsNotFound()
    {
        const string countryId = "US";
        const string languageId = "fr";
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetAllAsync<CountryNameResponse>(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        await Assert.ThrowsAsync<CxException>(() => context.Service.GetByLanguageAsync(countryId, languageId, Xunit.TestContext.Current.CancellationToken));

        context.CountryNameRepository.Verify(repository => repository.GetAllAsync<CountryNameResponse>(
            It.Is<Expression<Func<CountryName, bool>>>(predicate =>
                predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = "en" })
                && !predicate.Compile()(new CountryName { CountryId = "CA", LanguageId = languageId })),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion

    #region CreateAsync

    // Success case: verifies CreateAsync adds and returns country name when country language pair is new;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task CreateAsync_WhenCountryLanguagePairIsNew_AddsAndReturnsCountryName()
    {
        const string countryId = "US";
        var request = new CountryNameRequest
        {
            LanguageId = "fr",
            Name = "États-Unis",
            Nationality = "Américaine"
        };
        var expected = new CountryNameResponse
        {
            CountryId = countryId,
            LanguageId = "fr",
            LanguageName = "Français",
            Name = request.Name,
            Nationality = request.Nationality
        };
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetAllAsync<CountryName>(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var entity = new CountryName
        {
            CountryId = countryId,
            LanguageId = request.LanguageId,
            Name = request.Name,
            Nationality = request.Nationality
        };
        context.Mapper.Setup(mapper => mapper.Map<CountryName>(request)).Returns(entity);
        context.CountryNameRepository
            .Setup(repository => repository.AddAsync(It.IsAny<CountryName>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        context.Mapper.Setup(mapper => mapper.Map<CountryNameResponse>(entity)).Returns(expected);

        var result = await context.Service.CreateAsync(countryId, request, Xunit.TestContext.Current.CancellationToken);

        Assert.Equal(expected, result);
        context.LanguageRepository.Verify(repository => repository.GetByIdOrDefaultAsync(
            request.LanguageId, It.IsAny<CancellationToken>()), Times.Once);
        context.CountryNameRepository.Verify(repository => repository.AddAsync(
            It.Is<CountryName>(name => name.CountryId == countryId
                && name.LanguageId == request.LanguageId
                && name.Name == request.Name
                && name.Nationality == request.Nationality),
            It.IsAny<CancellationToken>()), Times.Once);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Failure case: verifies CreateAsync throws not found without adding when country does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task CreateAsync_WhenCountryDoesNotExist_ThrowsNotFoundWithoutAdding()
    {
        const string countryId = "XX";
        var request = new CountryNameRequest
        {
            LanguageId = "fr",
            Name = "Pays inexistant",
            Nationality = "Inconnue"
        };
        var context = CreateContext(countryId, countryExists: false);

        await Assert.ThrowsAsync<CxException>(() => context.Service.CreateAsync(countryId, request, Xunit.TestContext.Current.CancellationToken));

        context.CountryNameRepository.Verify(repository => repository.GetFirstOrDefaultAsync(
            It.IsAny<Expression<Func<CountryName, bool>>>(),
            It.IsAny<CancellationToken>()), Times.Never);
        context.CountryNameRepository.Verify(repository => repository.AddAsync(
            It.IsAny<CountryName>(), It.IsAny<CancellationToken>()), Times.Never);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // Failure case: verifies CreateAsync throws bad request without adding when language does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task CreateAsync_WhenLanguageDoesNotExist_ThrowsBadRequestWithoutAdding()
    {
        const string countryId = "US";
        const string languageId = "zz";
        var request = new CountryNameRequest
        {
            LanguageId = languageId,
            Name = "Unknown language",
            Nationality = "Unknown"
        };
        var context = CreateContext(countryId);
        context.LanguageRepository
            .Setup(repository => repository.GetByIdOrDefaultAsync(languageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Language?)null);

        await Assert.ThrowsAsync<CxException>(() => context.Service.CreateAsync(countryId, request, Xunit.TestContext.Current.CancellationToken));

        context.LanguageRepository.Verify(repository => repository.GetByIdOrDefaultAsync(languageId, It.IsAny<CancellationToken>()), Times.Once);
        context.CountryNameRepository.Verify(repository => repository.GetFirstOrDefaultAsync(
            It.IsAny<Expression<Func<CountryName, bool>>>(),
            It.IsAny<CancellationToken>()), Times.Never);
        context.CountryNameRepository.Verify(repository => repository.AddAsync(
            It.IsAny<CountryName>(), It.IsAny<CancellationToken>()), Times.Never);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // Failure case: verifies CreateAsync rejects duplicate when country already has translation in language;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task CreateAsync_WhenCountryAlreadyHasTranslationInLanguage_RejectsDuplicate()
    {
        const string countryId = "US";
        var request = new CountryNameRequest
        {
            LanguageId = "en",
            Name = "United States",
            Nationality = "American"
        };
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new CountryName
            {
                CountryId = countryId,
                LanguageId = request.LanguageId,
                Name = request.Name,
                Nationality = request.Nationality
            });

        await Assert.ThrowsAsync<CxException>(() => context.Service.CreateAsync(countryId, request, Xunit.TestContext.Current.CancellationToken));

        context.LanguageRepository.Verify(repository => repository.GetByIdOrDefaultAsync(
            request.LanguageId, It.IsAny<CancellationToken>()), Times.Once);
        context.CountryNameRepository.Verify(repository => repository.AddAsync(
            It.IsAny<CountryName>(), It.IsAny<CancellationToken>()), Times.Never);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies UpdateAsync updates designations and preserves country and language when translation exists;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task UpdateAsync_WhenTranslationExists_UpdatesDesignationsAndPreservesCountryAndLanguage()
    {
        const string countryId = "US";
        const string languageId = "en";
        var request = new CountryNameUpdateRequest
        {
            Name = "United States of America",
            Nationality = "American"
        };
        var existing = new CountryName
        {
            CountryId = countryId,
            LanguageId = languageId,
            Name = "United States",
            Nationality = "American"
        };
        var response = new CountryNameResponse
        {
            CountryId = countryId,
            LanguageId = languageId,
            LanguageName = "English",
            Name = request.Name,
            Nationality = request.Nationality
        };
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        context.Mapper
            .Setup(mapper => mapper.Map(request, existing))
            .Callback(() =>
            {
                existing.Name = request.Name;
                existing.Nationality = request.Nationality;
            })
            .Returns(existing);
        context.CountryNameRepository
            .Setup(repository => repository.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        context.Mapper.Setup(mapper => mapper.Map<CountryNameResponse>(existing)).Returns(response);

        var result = await context.Service.UpdateAsync(countryId, languageId, request, Xunit.TestContext.Current.CancellationToken);

        Assert.Same(response, result);
        Assert.Equal(countryId, existing.CountryId);
        Assert.Equal(languageId, existing.LanguageId);
        Assert.Equal(request.Name, existing.Name);
        Assert.Equal(request.Nationality, existing.Nationality);
        context.CountryNameRepository.Verify(repository => repository.GetFirstOrDefaultAsync(
            It.Is<Expression<Func<CountryName, bool>>>(predicate =>
                predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = "CA", LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = "fr" })),
            It.IsAny<CancellationToken>()), Times.Once);
        context.CountryNameRepository.Verify(repository => repository.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Failure case: verifies UpdateAsync throws not found without updating when translation does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task UpdateAsync_WhenTranslationDoesNotExist_ThrowsNotFoundWithoutUpdating()
    {
        const string countryId = "US";
        const string languageId = "en";
        var request = new CountryNameUpdateRequest { Name = "United States of America", Nationality = "American" };
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<CountryName, bool>>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((CountryName?)null);

        await Assert.ThrowsAsync<CxException>(() => context.Service.UpdateAsync(countryId, languageId, request, Xunit.TestContext.Current.CancellationToken));

        context.CountryNameRepository.Verify(repository => repository.UpdateAsync(
            It.IsAny<CountryName>(), It.IsAny<CancellationToken>()), Times.Never);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        context.Mapper.Verify(mapper => mapper.Map(
            It.IsAny<CountryNameUpdateRequest>(), It.IsAny<CountryName>()), Times.Never);
    }

    #endregion

    #region RemoveAsync

    // Success case: verifies RemoveAsync removes and saves it when translation exists;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task RemoveAsync_WhenTranslationExists_RemovesAndSavesIt()
    {
        const string countryId = "US";
        const string languageId = "en";
        using var cancellation = new CancellationTokenSource();
        var countryName = new CountryName { CountryId = countryId, LanguageId = languageId };
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<CountryName, bool>>>(), cancellation.Token))
            .ReturnsAsync(countryName);

        await context.Service.RemoveAsync(countryId, languageId, cancellation.Token);

        context.CountryNameRepository.Verify(repository => repository.GetFirstOrDefaultAsync(
            It.Is<Expression<Func<CountryName, bool>>>(predicate =>
                predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = "CA", LanguageId = languageId })
                && !predicate.Compile()(new CountryName { CountryId = countryId, LanguageId = "fr" })),
            cancellation.Token), Times.Once);
        context.CountryNameRepository.Verify(repository => repository.RemoveAsync(countryName, cancellation.Token), Times.Once);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    // Failure case: verifies RemoveAsync throws not found without removing when translation does not exist;
    // A pass confirms the invalid or missing case is handled;
    // Failure means it was accepted or mishandled.
    [Fact]
    public async Task RemoveAsync_WhenTranslationDoesNotExist_ThrowsNotFoundWithoutRemoving()
    {
        const string countryId = "US";
        const string languageId = "en";
        var context = CreateContext(countryId);
        context.CountryNameRepository
            .Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<CountryName, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CountryName?)null);

        await Assert.ThrowsAsync<CxException>(() => context.Service.RemoveAsync(countryId, languageId, Xunit.TestContext.Current.CancellationToken));

        context.CountryNameRepository.Verify(repository => repository.RemoveAsync(
            It.IsAny<CountryName>(), It.IsAny<CancellationToken>()), Times.Never);
        context.UnitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region TestHelpers

    private static TestContext CreateContext(string countryId, bool countryExists = true)
    {
        var countryRepository = new Mock<ICountryRepository>();
        countryRepository
            .Setup(repository => repository.GetByIdOrDefaultAsync<CountryDetailsResponse>(
                countryId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(countryExists ? new CountryDetailsResponse { Id = countryId } : null);

        var countryNameRepository = new Mock<ICountryNameRepository>();
        var countryNameCatalogOwner = new Mock<ICountryNameCatalogOwner>();
        var languageRepository = new Mock<ILanguageRepository>();
        languageRepository
            .Setup(repository => repository.GetByIdOrDefaultAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string languageId, CancellationToken _) => new Language { Id = languageId });
        var unitOfWork = new Mock<IReferenceDataUnitOfWork>();
        unitOfWork.SetupGet(work => work.Country).Returns(countryRepository.Object);
        unitOfWork.SetupGet(work => work.CountryName).Returns(countryNameRepository.Object);
        unitOfWork.SetupGet(work => work.Language).Returns(languageRepository.Object);

        var mapper = new Mock<IMapper>();
        return new TestContext(
            new CountryNameService(unitOfWork.Object, mapper.Object, countryNameCatalogOwner.Object),
            countryNameRepository,
            languageRepository,
            unitOfWork,
            mapper,
            countryNameCatalogOwner);
    }

    private sealed record TestContext(
        CountryNameService Service,
        Mock<ICountryNameRepository> CountryNameRepository,
        Mock<ILanguageRepository> LanguageRepository,
        Mock<IReferenceDataUnitOfWork> UnitOfWork,
        Mock<IMapper> Mapper,
        Mock<ICountryNameCatalogOwner> CountryNameCatalogOwner);

    #endregion
}
