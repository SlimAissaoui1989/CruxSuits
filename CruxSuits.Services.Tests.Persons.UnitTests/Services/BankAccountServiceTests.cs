using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class BankAccountServiceTests
{
    private readonly Mock<IPersonUnitOfWork> _work = new();
    private readonly Mock<INaturalPersonRepository> _persons = new();
    private readonly Mock<IOrganisationRepository> _organisations = new();
    private readonly Mock<IBankAccountRepository> _accounts = new();
    private readonly Mock<IBankAccountTypeRepository> _types = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly BankAccountService _service;
    private readonly Guid _ownerId = Guid.Parse("b0f8fc39-052c-4eca-911c-f42313ee5d81");
    private readonly Guid _otherOwnerId = Guid.Parse("c92e5455-07d5-41cf-b961-d6ad5221e4e6");
    private readonly CancellationToken _token = CancellationToken.None;

    public BankAccountServiceTests()
    {
        _work.SetupGet(work => work.NaturalPerson).Returns(_persons.Object);
        _work.SetupGet(work => work.Organisation).Returns(_organisations.Object);
        _work.SetupGet(work => work.BankAccount).Returns(_accounts.Object);
        _work.SetupGet(work => work.BankAccountType).Returns(_types.Object);
        _service = new BankAccountService(_work.Object, _mapper.Object);
    }

    #region GetAllAsync

    [Theory]
    [InlineData("Persons", false)]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    [InlineData("Organisations", true)]
    public async Task GetAllAsync_WhenOwnerExists_ReturnsOnlyOwnerAccounts(string ownerType, bool hasAccounts)
    {
        SetupOwner(ownerType);
        var expected = new List<BankAccountResponse>();
        if (hasAccounts)
            expected.Add(new BankAccountResponse { Id = 4, BankName = "Example Bank" });
        _accounts.Setup(repository => repository.GetAllAsync<BankAccountResponse>(
                It.IsAny<Expression<Func<BankAccount, bool>>>(), _token))
            .ReturnsAsync((Expression<Func<BankAccount, bool>> filter, CancellationToken _) =>
            {
                var matches = filter.Compile();
                Assert.True(matches(new BankAccount { PersonBaseId = _ownerId }));
                Assert.False(matches(new BankAccount { PersonBaseId = _otherOwnerId }));
                return expected;
            });

        Assert.Same(expected, await _service.GetAllAsync(ownerType, _ownerId, _token));
        _accounts.Verify(repository => repository.GetAllAsync<BankAccountResponse>(
            It.IsAny<Expression<Func<BankAccount, bool>>>(), _token), Times.Once);
    }

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetAllAsync_WhenOwnerIsMissing_ThrowsNotFound(string ownerType)
    {
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync(ownerType, _ownerId, _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _accounts.Verify(repository => repository.GetAllAsync<BankAccountResponse>(
            It.IsAny<Expression<Func<BankAccount, bool>>>(), _token), Times.Never);
    }

    #endregion

    #region GetByIdAsync

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetByIdAsync_WhenAccountBelongsToOwner_ReturnsAccount(string ownerType)
    {
        SetupOwner(ownerType);
        var entity = CreateEntity(_ownerId);
        var response = new BankAccountResponse { Id = 4, BankName = "Example Bank" };
        _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<BankAccountResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.GetByIdAsync(ownerType, _ownerId, 4, _token));
        _accounts.Verify(repository => repository.GetByIdOrDefaultAsync(4, _token), Times.Once);
    }

    [Theory]
    [InlineData("Persons", null)]
    [InlineData("Persons", "Persons")]
    [InlineData("Persons", "Organisations")]
    [InlineData("Organisations", null)]
    [InlineData("Organisations", "Persons")]
    [InlineData("Organisations", "Organisations")]
    public async Task GetByIdAsync_WhenAccountIsMissingOrOwnedByAnother_ThrowsNotFound(string ownerType, string? otherOwnerType)
    {
        SetupOwner(ownerType);
        if (otherOwnerType is not null)
        {
            SetupOtherOwner(otherOwnerType);
            _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(CreateEntity(_otherOwnerId));
        }

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(ownerType, _ownerId, 4, _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _mapper.VerifyNoOtherCalls();
    }

    #endregion

    #region CreateAsync

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task CreateAsync_WhenOwnerAndTypeAreValid_AddsAndSavesAccount(string ownerType)
    {
        SetupOwner(ownerType);
        SetupType(ownerType);
        var request = CreateRequest();
        var entity = CreateEntity(Guid.Empty);
        var response = new BankAccountResponse { Id = 4, BankName = "Example Bank" };
        _mapper.Setup(mapper => mapper.Map<BankAccount>(request)).Returns(entity);
        _mapper.Setup(mapper => mapper.Map<BankAccountResponse>(entity)).Returns(response);
        _accounts.Setup(repository => repository.AddAsync(entity, _token)).ReturnsAsync(entity);

        Assert.Same(response, await _service.CreateAsync(ownerType, _ownerId, request, _token));
        Assert.Equal(_ownerId, entity.PersonBaseId);
        _accounts.Verify(repository => repository.AddAsync(entity, _token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(_token), Times.Once);
    }

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task CreateAsync_WhenOwnerIsMissing_ThrowsNotFoundWithoutSaving(string ownerType)
    {
        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.CreateAsync(ownerType, _ownerId, CreateRequest(), _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("Persons", false)]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    [InlineData("Organisations", true)]
    public async Task CreateAsync_WhenTypeIsUnknownOrIncompatible_ThrowsBadRequestWithoutSaving(string ownerType, bool incompatible)
    {
        SetupOwner(ownerType);
        if (incompatible)
            SetupType(ownerType == "Persons" ? "Organisations" : "Persons");

        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.CreateAsync(ownerType, _ownerId, CreateRequest(), _token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        VerifyNoWrites();
    }

    #endregion

    #region UpdateAsync

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task UpdateAsync_WhenAccountAndTypeAreValid_UpdatesAndPreservesOwner(string ownerType)
    {
        SetupOwner(ownerType);
        SetupType(ownerType);
        var entity = CreateEntity(_ownerId);
        var request = new BankAccountRequest { BankName = "Updated Bank", Iban = "FR123", CountryId = 1, BankAccountTypeId = 2 };
        _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map(request, entity)).Returns(() =>
        {
            entity.BankName = request.BankName;
            return entity;
        });

        await _service.UpdateAsync(ownerType, _ownerId, 4, request, _token);

        Assert.Equal(4, entity.Id);
        Assert.Equal(_ownerId, entity.PersonBaseId);
        Assert.Equal("Updated Bank", entity.BankName);
        _mapper.Verify(mapper => mapper.Map(request, entity), Times.Once);
        _accounts.Verify(repository => repository.UpdateAsync(entity, _token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(_token), Times.Once);
    }

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task UpdateAsync_WhenOwnerIsMissing_ThrowsNotFoundWithoutSaving(string ownerType)
    {
        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.UpdateAsync(ownerType, _ownerId, 4, CreateRequest(), _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("Persons", null)]
    [InlineData("Persons", "Persons")]
    [InlineData("Persons", "Organisations")]
    [InlineData("Organisations", null)]
    [InlineData("Organisations", "Persons")]
    [InlineData("Organisations", "Organisations")]
    public async Task UpdateAsync_WhenAccountIsMissingOrOwnedByAnother_ThrowsNotFoundWithoutSaving(string ownerType, string? otherOwnerType)
    {
        SetupOwner(ownerType);
        var entity = CreateEntity(_otherOwnerId);
        if (otherOwnerType is not null)
        {
            SetupOtherOwner(otherOwnerType);
            _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);
        }

        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.UpdateAsync(ownerType, _ownerId, 4, CreateRequest(), _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        Assert.Equal(_otherOwnerId, entity.PersonBaseId);
        Assert.Equal("Example Bank", entity.BankName);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("Persons", false)]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    [InlineData("Organisations", true)]
    public async Task UpdateAsync_WhenTypeIsUnknownOrIncompatible_ThrowsBadRequestWithoutSaving(string ownerType, bool incompatible)
    {
        SetupOwner(ownerType);
        var entity = CreateEntity(_ownerId);
        _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);
        if (incompatible)
            SetupType(ownerType == "Persons" ? "Organisations" : "Persons");

        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.UpdateAsync(ownerType, _ownerId, 4, CreateRequest(), _token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal(_ownerId, entity.PersonBaseId);
        Assert.Equal("Example Bank", entity.BankName);
        _mapper.VerifyNoOtherCalls();
        VerifyNoWrites();
    }

    #endregion

    #region RemoveAsync

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task RemoveAsync_WhenAccountBelongsToOwner_RemovesAndSaves(string ownerType)
    {
        SetupOwner(ownerType);
        var entity = CreateEntity(_ownerId);
        _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);

        await _service.RemoveAsync(ownerType, _ownerId, 4, _token);

        _accounts.Verify(repository => repository.RemoveAsync(entity, _token), Times.Once);
        _work.Verify(work => work.SaveChangesAsync(_token), Times.Once);
    }

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task RemoveAsync_WhenOwnerIsMissing_ThrowsNotFoundWithoutSaving(string ownerType)
    {
        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(ownerType, _ownerId, 4, _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        VerifyNoWrites();
    }

    [Theory]
    [InlineData("Persons", null)]
    [InlineData("Persons", "Persons")]
    [InlineData("Persons", "Organisations")]
    [InlineData("Organisations", null)]
    [InlineData("Organisations", "Persons")]
    [InlineData("Organisations", "Organisations")]
    public async Task RemoveAsync_WhenAccountIsMissingOrOwnedByAnother_ThrowsNotFoundWithoutSaving(string ownerType, string? otherOwnerType)
    {
        SetupOwner(ownerType);
        var entity = CreateEntity(_otherOwnerId);
        if (otherOwnerType is not null)
        {
            SetupOtherOwner(otherOwnerType);
            _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(entity);
        }

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(ownerType, _ownerId, 4, _token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        Assert.Equal(_otherOwnerId, entity.PersonBaseId);
        Assert.Equal("Example Bank", entity.BankName);
        VerifyNoWrites();
    }

    #endregion

    [Theory]
    [InlineData("Persons", false)]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    [InlineData("Organisations", true)]
    public async Task CreateOrUpdate_WhenTypeIsShared_AcceptsEitherOwner(string ownerType, bool update)
    {
        SetupOwner(ownerType);
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(2, _token))
            .ReturnsAsync(new BankAccountType { Id = 2, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true });
        var request = CreateRequest();
        var account = CreateEntity(_ownerId);
        if (update)
        {
            _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(account);

            await _service.UpdateAsync(ownerType, _ownerId, 4, request, _token);

            _accounts.Verify(repository => repository.UpdateAsync(account, _token), Times.Once);
        }
        else
        {
            _mapper.Setup(mapper => mapper.Map<BankAccount>(request)).Returns(account);
            _accounts.Setup(repository => repository.AddAsync(account, _token)).ReturnsAsync(account);

            await _service.CreateAsync(ownerType, _ownerId, request, _token);

            _accounts.Verify(repository => repository.AddAsync(account, _token), Times.Once);
            Assert.Equal(_ownerId, account.PersonBaseId);
        }

        _work.Verify(work => work.SaveChangesAsync(_token), Times.Once);
    }

    [Theory]
    [InlineData("Persons", false)]
    [InlineData("Persons", true)]
    [InlineData("Organisations", false)]
    [InlineData("Organisations", true)]
    public async Task CreateOrUpdate_WhenTypeIsDeleted_RejectsWithoutSaving(string ownerType, bool update)
    {
        SetupOwner(ownerType);
        var account = CreateEntity(_ownerId);
        _accounts.Setup(repository => repository.GetByIdOrDefaultAsync(4, _token)).ReturnsAsync(account);
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(2, _token))
            .ReturnsAsync(new BankAccountType
            {
                Id = 2, IsDeleted = true, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true
            });

        var exception = await Assert.ThrowsAsync<CxException>(async () =>
        {
            if (update)
                await _service.UpdateAsync(ownerType, _ownerId, 4, CreateRequest(), _token);
            else
                await _service.CreateAsync(ownerType, _ownerId, CreateRequest(), _token);
        });

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal(_ownerId, account.PersonBaseId);
        Assert.Equal("Example Bank", account.BankName);
        _mapper.VerifyNoOtherCalls();
        VerifyNoWrites();
    }

    private void SetupOwner(string ownerType)
    {
        if (ownerType == "Persons")
            _persons.Setup(repository => repository.GetByIdOrDefaultAsync(_ownerId, _token))
                .ReturnsAsync(new NaturalPerson { Id = _ownerId });
        else
            _organisations.Setup(repository => repository.GetByIdOrDefaultAsync(_ownerId, _token))
                .ReturnsAsync(new Organisation { Id = _ownerId });
    }

    private void SetupOtherOwner(string ownerType)
    {
        if (ownerType == "Persons")
            _persons.Setup(repository => repository.GetByIdOrDefaultAsync(_otherOwnerId, _token))
                .ReturnsAsync(new NaturalPerson { Id = _otherOwnerId });
        else
            _organisations.Setup(repository => repository.GetByIdOrDefaultAsync(_otherOwnerId, _token))
                .ReturnsAsync(new Organisation { Id = _otherOwnerId });
    }

    private void SetupType(string ownerType) =>
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(2, _token))
            .ReturnsAsync(new BankAccountType
            {
                Id = 2,
                IsNaturalPersonBankAccountType = ownerType == "Persons",
                IsOrganisationBankAccountType = ownerType == "Organisations"
            });

    private static BankAccountRequest CreateRequest() =>
        new() { BankName = "Example Bank", Iban = "FR123", CountryId = 1, BankAccountTypeId = 2 };

    private static BankAccount CreateEntity(Guid ownerId) =>
        new() { Id = 4, PersonBaseId = ownerId, BankName = "Example Bank", Iban = "FR123", CountryId = 1, BankAccountTypeId = 2 };

    private void VerifyNoWrites()
    {
        _accounts.Verify(repository => repository.AddAsync(It.IsAny<BankAccount>(), _token), Times.Never);
        _accounts.Verify(repository => repository.UpdateAsync(It.IsAny<BankAccount>(), _token), Times.Never);
        _accounts.Verify(repository => repository.RemoveAsync(It.IsAny<BankAccount>(), _token), Times.Never);
        _work.Verify(work => work.SaveChangesAsync(_token), Times.Never);
    }
}
