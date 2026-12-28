using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class BankAccountTypeServiceTests
{
    private readonly Mock<IPersonUnitOfWork> _work = new();
    private readonly Mock<IBankAccountTypeRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly BankAccountTypeService _service;

    public BankAccountTypeServiceTests()
    {
        _work.SetupGet(work => work.BankAccountType).Returns(_repository.Object);
        _service = new BankAccountTypeService(_work.Object, _mapper.Object);
    }

    [Theory]
    [InlineData(null, new[] { 1, 2, 3 })]
    [InlineData("", new[] { 1, 2, 3 })]
    [InlineData("Persons", new[] { 1, 3 })]
    [InlineData("persons", new[] { 1, 3 })]
    [InlineData("Organisations", new[] { 2, 3 })]
    [InlineData("organisations", new[] { 2, 3 })]
    public async Task GetAllAsync_FiltersByOwnerKind(string? owner, int[] expected)
    {
        var token = TestContext.Current.CancellationToken;
        BankAccountType[] types =
        [
            new() { Id = 1, IsNaturalPersonBankAccountType = true },
            new() { Id = 2, IsOrganisationBankAccountType = true },
            new() { Id = 3, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true }
        ];
        _repository.Setup(repository => repository.GetAllLocalizedAsync<BankAccountTypeResponse>(
                It.IsAny<Expression<Func<BankAccountType, bool>>?>(), "fr", token))
            .ReturnsAsync((Expression<Func<BankAccountType, bool>>? filter, string _, CancellationToken _) =>
                types.Where(type => filter is null || filter.Compile()(type))
                    .Select(type => new BankAccountTypeResponse { Id = type.Id }).ToList());

        var result = await _service.GetAllAsync(owner, "fr", token);

        Assert.Equal(expected, result.Select(type => type.Id).Order());
    }

    [Fact]
    public async Task GetAllAsync_WhenOwnerIsUnsupported_ThrowsBadRequest()
    {
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync("Companies", "fr", TestContext.Current.CancellationToken));
        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
    }

    [Theory]
    [InlineData("en", "Current account")]
    [InlineData("fr", "Compte courant")]
    public async Task GetByIdAsync_ReturnsLocalizedRepositoryResponse(string languageId, string name)
    {
        var token = TestContext.Current.CancellationToken;
        var response = new BankAccountTypeResponse { Id = 4, Name = name };
        _repository.Setup(repository => repository.GetByIdOrDefaultLocalizedAsync<BankAccountTypeResponse>(4, languageId, token)).ReturnsAsync(response);

        Assert.Same(response, await _service.GetByIdAsync(4, languageId, token));
    }

    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(4, "fr", TestContext.Current.CancellationToken));
        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task CreateAsync_AddsAndSaves(bool naturalPerson, bool organisation)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeRequest { IsNaturalPersonBankAccountType = naturalPerson, IsOrganisationBankAccountType = organisation };
        var entity = new BankAccountType();
        var response = new BankAccountTypeResponse { Id = 4 };
        _mapper.Setup(mapper => mapper.Map<BankAccountType>(request)).Returns(() =>
        {
            entity.IsNaturalPersonBankAccountType = request.IsNaturalPersonBankAccountType;
            entity.IsOrganisationBankAccountType = request.IsOrganisationBankAccountType;
            return entity;
        });
        _repository.Setup(repository => repository.AddAsync(entity, token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<BankAccountTypeResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.CreateAsync(request, token));
        Assert.Equal(naturalPerson, entity.IsNaturalPersonBankAccountType);
        Assert.Equal(organisation, entity.IsOrganisationBankAccountType);
        _repository.Verify(repository => repository.AddAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenUnavailable_ThrowsBadRequestWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(new BankAccountTypeRequest(), token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _mapper.VerifyNoOtherCalls();
        _repository.Verify(repository => repository.AddAsync(It.IsAny<BankAccountType>(), token), Times.Never);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Never);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task UpdateAsync_MapsAndSavesExistingType(bool naturalPerson, bool organisation)
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountType { Id = 4, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true };
        var request = new BankAccountTypeRequest { IsNaturalPersonBankAccountType = naturalPerson, IsOrganisationBankAccountType = organisation };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(4, token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map(request, entity)).Returns(() =>
        {
            entity.IsNaturalPersonBankAccountType = request.IsNaturalPersonBankAccountType;
            entity.IsOrganisationBankAccountType = request.IsOrganisationBankAccountType;
            return entity;
        });

        await _service.UpdateAsync(4, request, token);

        Assert.Equal(naturalPerson, entity.IsNaturalPersonBankAccountType);
        Assert.Equal(organisation, entity.IsOrganisationBankAccountType);
        _mapper.Verify(mapper => mapper.Map(request, entity), Times.Once);
        _repository.Verify(repository => repository.UpdateAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenUnavailable_ThrowsBadRequestWithoutSaving()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountType { Id = 4, IsNaturalPersonBankAccountType = true };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(4, token)).ReturnsAsync(entity);
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(4, new BankAccountTypeRequest(), token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.True(entity.IsNaturalPersonBankAccountType);
        Assert.False(entity.IsOrganisationBankAccountType);
        _mapper.VerifyNoOtherCalls();
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<BankAccountType>(), token), Times.Never);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateAsync_WhenMissingOrDeletedAndUnavailable_ThrowsNotFound(bool deleted)
    {
        var token = TestContext.Current.CancellationToken;
        if (deleted)
            _repository.Setup(repository => repository.GetByIdOrDefaultAsync(4, token))
                .ReturnsAsync(new BankAccountType { Id = 4, IsDeleted = true });

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(4, new BankAccountTypeRequest(), token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _mapper.VerifyNoOtherCalls();
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<BankAccountType>(), token), Times.Never);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateOrRemove_WhenMissingOrDeleted_ThrowsNotFound(bool remove)
    {
        var token = TestContext.Current.CancellationToken;
        var exception = await Assert.ThrowsAsync<CxException>(() => remove
            ? _service.RemoveAsync(4, token)
            : _service.UpdateAsync(4, new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true }, token));
        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);

        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(4, token))
            .ReturnsAsync(new BankAccountType { Id = 4, IsDeleted = true });
        exception = await Assert.ThrowsAsync<CxException>(() => remove
            ? _service.RemoveAsync(4, token)
            : _service.UpdateAsync(4, new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true }, token));
        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_RemovesAndSavesExistingType()
    {
        var token = TestContext.Current.CancellationToken;
        var entity = new BankAccountType { Id = 4 };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(4, token)).ReturnsAsync(entity);

        await _service.RemoveAsync(4, token);

        _repository.Verify(repository => repository.RemoveAsync(entity, token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(token), Times.Once);
    }
}
