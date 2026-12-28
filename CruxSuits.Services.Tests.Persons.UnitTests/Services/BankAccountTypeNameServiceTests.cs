using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class BankAccountTypeNameServiceTests
{
    private readonly Mock<IPersonUnitOfWork> _work = new();
    private readonly Mock<IBankAccountTypeRepository> _types = new();
    private readonly Mock<IBankAccountTypeNameRepository> _names = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IReferenceDatasClient> _referenceData = new();
    private readonly BankAccountTypeNameService _service;

    public BankAccountTypeNameServiceTests()
    {
        _work.SetupGet(work => work.BankAccountType).Returns(_types.Object);
        _work.SetupGet(work => work.BankAccountTypeName).Returns(_names.Object);
        _service = new BankAccountTypeNameService(_work.Object, _mapper.Object, _referenceData.Object);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAllAsync_WhenTypeExists_ReturnsItsTranslations(bool hasTranslations)
    {
        var token = TestContext.Current.CancellationToken;
        SetupExistingType(token);
        var expected = new List<BankAccountTypeNameResponse>();
        if (hasTranslations)
        {
            expected.Add(new() { BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" });
            expected.Add(new() { BankAccountTypeId = 4, LanguageId = "fr", Name = "Compte courant" });
            expected.Add(new() { BankAccountTypeId = 4, LanguageId = "ar", Name = "حساب جاري" });
        }
        _names.Setup(repository => repository.GetAllAsync<BankAccountTypeNameResponse>(
                It.IsAny<Expression<Func<BankAccountTypeName, bool>>>(), token))
            .ReturnsAsync((Expression<Func<BankAccountTypeName, bool>> filter, CancellationToken _) =>
            {
                Assert.True(filter.Compile()(new BankAccountTypeName { BankAccountTypeId = 4 }));
                Assert.False(filter.Compile()(new BankAccountTypeName { BankAccountTypeId = 5 }));
                return expected;
            });

        Assert.Same(expected, await _service.GetAllAsync(4, token));
        _types.Verify(repository => repository.GetByIdOrDefaultAsync(4, token), Times.Once);
        _names.Verify(repository => repository.GetAllAsync<BankAccountTypeNameResponse>(
            It.IsAny<Expression<Func<BankAccountTypeName, bool>>>(), token), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WhenTypeIsMissing_ThrowsNotFound()
    {
        var token = TestContext.Current.CancellationToken;

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync(4, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _names.Verify(repository => repository.GetAllAsync<BankAccountTypeNameResponse>(
            It.IsAny<Expression<Func<BankAccountTypeName, bool>>>(), token), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTranslationExists_ReturnsMatchingName()
    {
        var token = TestContext.Current.CancellationToken;
        var expected = new BankAccountTypeNameResponse { BankAccountTypeId = 4, LanguageId = "fr", Name = "Compte courant" };
        _names.Setup(repository => repository.GetFirstOrDefaultAsync<BankAccountTypeNameResponse>(
                It.IsAny<Expression<Func<BankAccountTypeName, bool>>>(), token))
            .ReturnsAsync((Expression<Func<BankAccountTypeName, bool>> filter, CancellationToken _) =>
            {
                AssertTranslationFilter(filter, "fr");
                return expected;
            });

        Assert.Same(expected, await _service.GetByIdAsync(4, "fr", token));
    }

    [Fact]
    public async Task GetByIdAsync_WhenTranslationIsMissing_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.GetByIdAsync(4, "fr", TestContext.Current.CancellationToken));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    [Theory]
    [InlineData("en", "Checking")]
    [InlineData("fr", "Compte courant")]
    [InlineData("ar", "حساب جاري")]
    public async Task CreateAsync_WhenValid_AddsAndSavesTranslation(string languageId, string value)
    {
        var token = TestContext.Current.CancellationToken;
        SetupExistingType(token);
        SetupLanguages(token);
        var request = new BankAccountTypeNameRequest { LanguageId = languageId, Name = value };
        var entity = new BankAccountTypeName { LanguageId = languageId, Name = value };
        var response = new BankAccountTypeNameResponse { BankAccountTypeId = 4, LanguageId = languageId, Name = value };
        _mapper.Setup(mapper => mapper.Map<BankAccountTypeName>(request)).Returns(entity);
        _mapper.Setup(mapper => mapper.Map<BankAccountTypeNameResponse>(entity)).Returns(response);
        _names.Setup(repository => repository.AddAsync(entity, token)).ReturnsAsync(entity);

        var result = await _service.CreateAsync(4, request, token);

        Assert.Same(response, result);
        Assert.Equal(4, entity.BankAccountTypeId);
        Assert.Equal(languageId, entity.LanguageId);
        Assert.Equal(value, entity.Name);
        _names.Verify(repository => repository.AddAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenTranslationExists_ThrowsConflictWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupExistingType(token);
        SetupLanguages(token);
        SetupExistingName(token, new BankAccountTypeName { BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" });
        var request = new BankAccountTypeNameRequest { LanguageId = "en", Name = "Another name" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(4, request, token));

        Assert.Equal(CxHttpStatusCode.Conflict, exception.StatusCode);
        VerifyNoWrites(token);
    }

    [Fact]
    public async Task CreateAsync_WhenTypeIsMissing_ThrowsNotFoundWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeNameRequest { LanguageId = "en", Name = "Checking" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(4, request, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites(token);
    }

    [Fact]
    public async Task CreateAsync_WhenLanguageIsUnsupported_ThrowsBadRequestWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupExistingType(token);
        SetupLanguages(token);
        var request = new BankAccountTypeNameRequest { LanguageId = "XX", Name = "Checking" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(4, request, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        VerifyNoWrites(token);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WhenNameIsBlank_ThrowsBadRequestWithoutSaving(string name)
    {
        var token = TestContext.Current.CancellationToken;
        SetupExistingType(token);
        SetupLanguages(token);
        var request = new BankAccountTypeNameRequest { LanguageId = "en", Name = name };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(4, request, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        VerifyNoWrites(token);
    }

    [Fact]
    public async Task UpdateAsync_WhenTranslationExists_UpdatesNameAndPreservesKeys()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountTypeName { Id = 7, BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" };
        SetupExistingName(token, entity);
        var request = new UpdateBankAccountTypeNameRequest { Name = "Checking account" };
        _mapper.Setup(mapper => mapper.Map(request, entity)).Returns(() =>
        {
            entity.Name = request.Name;
            return entity;
        });

        await _service.UpdateAsync(4, "en", request, token);

        Assert.Equal(7, entity.Id);
        Assert.Equal(4, entity.BankAccountTypeId);
        Assert.Equal("en", entity.LanguageId);
        Assert.Equal("Checking account", entity.Name);
        _mapper.Verify(mapper => mapper.Map(request, entity), Times.Once);
        _names.Verify(repository => repository.UpdateAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenNameIsBlank_ThrowsBadRequestWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountTypeName { Id = 7, BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" };
        SetupExistingName(token, entity);
        var request = new UpdateBankAccountTypeNameRequest { Name = " " };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(4, "en", request, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal("Checking", entity.Name);
        _mapper.VerifyNoOtherCalls();
        VerifyNoWrites(token);
    }

    [Fact]
    public async Task RemoveAsync_WhenTranslationExists_RemovesAndSaves()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountTypeName { Id = 7, BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" };
        SetupExistingName(token, entity);

        await _service.RemoveAsync(4, "en", token);

        _names.Verify(repository => repository.RemoveAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateOrRemoveAsync_WhenTranslationIsMissing_ThrowsNotFoundWithoutSaving(bool remove)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new UpdateBankAccountTypeNameRequest { Name = "Checking account" };

        var exception = await Assert.ThrowsAsync<CxException>(() => remove
            ? _service.RemoveAsync(4, "en", token)
            : _service.UpdateAsync(4, "en", request, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites(token);
    }

    private void SetupExistingType(CancellationToken token) =>
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(4, token))
            .ReturnsAsync(new BankAccountType { Id = 4 });

    private void SetupLanguages(CancellationToken token) =>
        _referenceData.Setup(client => client.GetLanguagesAsync(token))
            .ReturnsAsync(new List<LanguageResponse> { new() { Id = "en" }, new() { Id = "fr" }, new() { Id = "ar" } });

    private void SetupExistingName(CancellationToken token, BankAccountTypeName entity) =>
        _names.Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<BankAccountTypeName, bool>>>(), token))
            .ReturnsAsync((Expression<Func<BankAccountTypeName, bool>> filter, CancellationToken _) =>
            {
                AssertTranslationFilter(filter, entity.LanguageId);
                return entity;
            });

    private static void AssertTranslationFilter(Expression<Func<BankAccountTypeName, bool>> filter, string languageId)
    {
        var matches = filter.Compile();
        Assert.True(matches(new BankAccountTypeName { BankAccountTypeId = 4, LanguageId = languageId }));
        Assert.False(matches(new BankAccountTypeName { BankAccountTypeId = 5, LanguageId = languageId }));
        Assert.False(matches(new BankAccountTypeName { BankAccountTypeId = 4, LanguageId = "other" }));
    }

    private void VerifyNoWrites(CancellationToken token)
    {
        _names.Verify(repository => repository.AddAsync(It.IsAny<BankAccountTypeName>(), token), Times.Never);
        _names.Verify(repository => repository.UpdateAsync(It.IsAny<BankAccountTypeName>(), token), Times.Never);
        _names.Verify(repository => repository.RemoveAsync(It.IsAny<BankAccountTypeName>(), token), Times.Never);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Never);
    }
}
