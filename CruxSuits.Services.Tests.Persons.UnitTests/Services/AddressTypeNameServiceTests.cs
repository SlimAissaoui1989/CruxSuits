using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class AddressTypeNameServiceTests
{
    private const int AddressTypeId = 4;
    private const string LanguageId = "fr";
    private readonly Mock<IPersonUnitOfWork> _unitOfWork = new();
    private readonly Mock<IAddressTypeRepository> _types = new();
    private readonly Mock<IAddressTypeNameRepository> _names = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IReferenceDatasClient> _referenceData = new();
    private readonly AddressTypeNameService _service;

    public AddressTypeNameServiceTests()
    {
        _unitOfWork.SetupGet(work => work.AddressType).Returns(_types.Object);
        _unitOfWork.SetupGet(work => work.AddressTypeName).Returns(_names.Object);
        _service = new AddressTypeNameService(_unitOfWork.Object, _mapper.Object, _referenceData.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsNamesForRequestedAddressType()
    {
        var token = TestContext.Current.CancellationToken;
        var rows = new List<AddressTypeName>
        {
            new() { AddressTypeId = 4, LanguageId = "en", Name = "Home" },
            new() { AddressTypeId = 4, LanguageId = "fr", Name = "Domicile" },
            new() { AddressTypeId = 5, LanguageId = "fr", Name = "Travail" }
        };
        SetupType(token);
        SetupNames(rows, token);

        var result = await _service.GetAllAsync(AddressTypeId, token);

        Assert.Equal(2, result.Count);
        Assert.All(result, name => Assert.Equal(AddressTypeId, name.AddressTypeId));
        Assert.Contains(result, name => name.LanguageId == "fr" && name.Name == "Domicile");
        Assert.Contains(result, name => name.LanguageId == "en" && name.Name == "Home");
    }

    [Fact]
    public async Task GetAllAsync_WhenTypeHasNoNames_ReturnsEmptyList()
    {
        var token = TestContext.Current.CancellationToken;
        SetupType(token);
        SetupNames([], token);

        Assert.Empty(await _service.GetAllAsync(AddressTypeId, token));
    }

    [Fact]
    public async Task GetAllAsync_WhenTypeIsMissing_ThrowsNotFound()
    {
        var token = TestContext.Current.CancellationToken;
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, token))
            .ReturnsAsync((AddressType?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync(AddressTypeId, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task GetAllAsync_WhenTypeIsDeleted_ThrowsNotFound()
    {
        var token = TestContext.Current.CancellationToken;
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, token))
            .ReturnsAsync(new AddressType { Id = AddressTypeId, IsDeleted = true });

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync(AddressTypeId, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsRequestedTranslation()
    {
        var token = TestContext.Current.CancellationToken;
        SetupNames(
        [
            new() { AddressTypeId = 4, LanguageId = "en", Name = "Home" },
            new() { AddressTypeId = 4, LanguageId = "fr", Name = "Domicile" },
            new() { AddressTypeId = 5, LanguageId = "fr", Name = "Travail" }
        ], token);

        var result = await _service.GetByIdAsync(AddressTypeId, LanguageId, token);

        Assert.Equal(AddressTypeId, result.AddressTypeId);
        Assert.Equal(LanguageId, result.LanguageId);
        Assert.Equal("Domicile", result.Name);
    }

    [Theory]
    [InlineData(4, "fr")]
    [InlineData(5, "en")]
    public async Task GetByIdAsync_WhenTranslationIsMissing_ThrowsNotFound(int id, string language)
    {
        var token = TestContext.Current.CancellationToken;
        SetupNames([new() { AddressTypeId = 4, LanguageId = "en", Name = "Home" }], token);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(id, language, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    [Fact]
    public async Task CreateAsync_AddsTranslationAndSaves()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = "Domicile" };
        var entity = new AddressTypeName { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = request.Name };
        var response = new AddressTypeNameResponse { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = request.Name };
        SetupType(token);
        SetupLanguages(token);
        SetupNames([], token);
        _mapper.Setup(mapper => mapper.Map<AddressTypeName>(request)).Returns(entity);
        _names.Setup(repository => repository.AddAsync(entity, token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<AddressTypeNameResponse>(entity)).Returns(response);

        var result = await _service.CreateAsync(AddressTypeId, request, token);

        Assert.Same(response, result);
        _names.Verify(repository => repository.AddAsync(entity, token), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenTranslationExists_ThrowsConflictWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupType(token);
        SetupLanguages(token);
        SetupNames([new() { AddressTypeId = 4, LanguageId = "fr", Name = "Domicile" }], token);
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = "Another name" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(AddressTypeId, request, token));

        Assert.Equal(CxHttpStatusCode.Conflict, exception.StatusCode);
        VerifyNoWrites();
    }

    [Fact]
    public async Task CreateAsync_WhenTypeIsMissing_ThrowsNotFoundWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, token))
            .ReturnsAsync((AddressType?)null);
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = "Domicile" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(AddressTypeId, request, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    [Fact]
    public async Task CreateAsync_WhenLanguageIsUnsupported_ThrowsBadRequestWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupType(token);
        SetupLanguages(token);
        var request = new AddressTypeNameRequest { LanguageId = "zz", Name = "Name" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(AddressTypeId, request, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_WhenNameIsBlank_ThrowsBadRequestWithoutSaving(string name)
    {
        var token = TestContext.Current.CancellationToken;
        SetupType(token);
        SetupLanguages(token);
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = name };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(AddressTypeId, request, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        VerifyNoWrites();
    }

    [Fact]
    public async Task UpdateAsync_UpdatesOnlyRequestedTranslationAndSaves()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new AddressTypeName { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = "Domicile" };
        var request = new UpdateAddressTypeNameRequest { Name = "Home address" };
        SetupNames([entity], token);
        _mapper.Setup(mapper => mapper.Map(request, entity)).Callback(() => entity.Name = request.Name).Returns(entity);
        _names.Setup(repository => repository.UpdateAsync(entity, token)).ReturnsAsync(entity);

        await _service.UpdateAsync(AddressTypeId, LanguageId, request, token);

        Assert.Equal("Home address", entity.Name);
        Assert.Equal(AddressTypeId, entity.AddressTypeId);
        Assert.Equal(LanguageId, entity.LanguageId);
        _names.Verify(repository => repository.UpdateAsync(entity, token), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenTranslationIsMissing_ThrowsNotFoundWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupNames([], token);
        var request = new UpdateAddressTypeNameRequest { Name = "Home address" };

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(AddressTypeId, LanguageId, request, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task UpdateAsync_WhenNameIsBlank_DoesNotModifyTranslation(string name)
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new AddressTypeName { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = "Domicile" };
        SetupNames([entity], token);

        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.UpdateAsync(AddressTypeId, LanguageId, new UpdateAddressTypeNameRequest { Name = name }, token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal("Domicile", entity.Name);
        _mapper.Verify(mapper => mapper.Map(It.IsAny<UpdateAddressTypeNameRequest>(), entity), Times.Never);
        VerifyNoWrites();
    }

    [Fact]
    public async Task RemoveAsync_RemovesRequestedTranslationAndSaves()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new AddressTypeName { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = "Domicile" };
        SetupNames([entity], token);
        _names.Setup(repository => repository.RemoveAsync(entity, token)).Returns(Task.CompletedTask);

        await _service.RemoveAsync(AddressTypeId, LanguageId, token);

        _names.Verify(repository => repository.RemoveAsync(entity, token), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_WhenTranslationIsMissing_ThrowsNotFoundWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        SetupNames([], token);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(AddressTypeId, LanguageId, token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    private void SetupType(CancellationToken token) =>
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, token))
            .ReturnsAsync(new AddressType { Id = AddressTypeId });

    private void SetupLanguages(CancellationToken token) =>
        _referenceData.Setup(client => client.GetLanguagesAsync(token))
            .ReturnsAsync(new List<LanguageResponse> { new() { Id = "en" }, new() { Id = "fr" }, new() { Id = "ar" } });

    private void SetupNames(List<AddressTypeName> rows, CancellationToken token)
    {
        _names.Setup(repository => repository.GetAllAsync<AddressTypeNameResponse>(
                It.IsAny<Expression<Func<AddressTypeName, bool>>?>(), token))
            .ReturnsAsync((Expression<Func<AddressTypeName, bool>>? filter, CancellationToken _) =>
                rows.Where(row => filter is null || filter.Compile()(row)).Select(ToResponse).ToList());

        _names.Setup(repository => repository.GetFirstOrDefaultAsync<AddressTypeNameResponse>(
                It.IsAny<Expression<Func<AddressTypeName, bool>>?>(), token))
            .ReturnsAsync((Expression<Func<AddressTypeName, bool>>? filter, CancellationToken _) =>
                rows.Where(row => filter is null || filter.Compile()(row)).Select(ToResponse).FirstOrDefault());

        _names.Setup(repository => repository.GetFirstOrDefaultAsync(
                It.IsAny<Expression<Func<AddressTypeName, bool>>?>(), token))
            .ReturnsAsync((Expression<Func<AddressTypeName, bool>>? filter, CancellationToken _) =>
                rows.FirstOrDefault(row => filter is null || filter.Compile()(row)));
    }

    private static AddressTypeNameResponse ToResponse(AddressTypeName name) => new()
    {
        AddressTypeId = name.AddressTypeId,
        LanguageId = name.LanguageId,
        Name = name.Name
    };

    private void VerifyNoWrites()
    {
        _names.Verify(repository => repository.AddAsync(It.IsAny<AddressTypeName>(), It.IsAny<CancellationToken>()), Times.Never);
        _names.Verify(repository => repository.UpdateAsync(It.IsAny<AddressTypeName>(), It.IsAny<CancellationToken>()), Times.Never);
        _names.Verify(repository => repository.RemoveAsync(It.IsAny<AddressTypeName>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
