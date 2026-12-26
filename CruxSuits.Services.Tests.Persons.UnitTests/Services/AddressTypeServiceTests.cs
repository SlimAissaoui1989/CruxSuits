using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class AddressTypeServiceTests
{
    private const int AddressTypeId = 12;
    private readonly Mock<IPersonUnitOfWork> _unitOfWork = new();
    private readonly Mock<IAddressTypeRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly AddressTypeService _service;

    public AddressTypeServiceTests()
    {
        _unitOfWork.SetupGet(work => work.AddressType).Returns(_repository.Object);
        _service = new AddressTypeService(_unitOfWork.Object, _mapper.Object);
    }

    #region GetAllAsync

    [Fact]
    public async Task GetAllAsync_WhenOwnerTypeIsUnsupported_ThrowsBadRequestWithoutQuerying()
    {
        var token = TestContext.Current.CancellationToken;

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetAllAsync("Companies", "fr", token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _repository.Verify(repository => repository.GetAllLocalizedAsync<AddressTypeResponse>(
            It.IsAny<Expression<Func<AddressType, bool>>?>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // Success case: verifies owner filtering includes shared types and excludes deleted types.
    [Theory]
    [InlineData(null, new[] { 1, 2, 3 })]
    [InlineData("Persons", new[] { 1, 3 })]
    [InlineData("Organisations", new[] { 2, 3 })]
    public async Task GetAllAsync_ReturnsOnlyEligibleActiveTypes(string? personBaseType, int[] expectedIds)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var rows = new List<AddressType>
        {
            new() { Id = 1, IsNaturalPersonAddressType = true },
            new() { Id = 2, IsOrganisationAddressType = true },
            new() { Id = 3, IsNaturalPersonAddressType = true, IsOrganisationAddressType = true },
            new() { Id = 4, IsNaturalPersonAddressType = true, IsOrganisationAddressType = true, IsDeleted = true }
        };
        _repository.Setup(repository => repository.GetAllLocalizedAsync<AddressTypeResponse>(
                It.IsAny<Expression<Func<AddressType, bool>>?>(), "fr", cancellationToken))
            .ReturnsAsync((Expression<Func<AddressType, bool>>? filter, string _, CancellationToken _) =>
                [.. rows.Where(row => !row.IsDeleted && (filter is null || filter.Compile()(row)))
                    .Select(type => new AddressTypeResponse
                    {
                        Id = type.Id,
                        Name = $"Type {type.Id}",
                        IsNaturalPersonAddressType = type.IsNaturalPersonAddressType,
                        IsOrganisationAddressType = type.IsOrganisationAddressType
                    })]);

        var result = await _service.GetAllAsync(personBaseType, "fr", cancellationToken);

        Assert.Equal(expectedIds, result.Select(type => type.Id).OrderBy(id => id));
        Assert.All(result, type => Assert.Equal($"Type {type.Id}", type.Name));
        _repository.Verify(repository => repository.GetAllLocalizedAsync<AddressTypeResponse>(
            It.IsAny<Expression<Func<AddressType, bool>>?>(), "fr", cancellationToken), Times.Once);
    }

    // Success case: verifies an empty catalog returns an empty collection.
    [Fact]
    public async Task GetAllAsync_WhenNoTypesExist_ReturnsEmptyList()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _repository.Setup(repository => repository.GetAllLocalizedAsync<AddressTypeResponse>(null, "en", cancellationToken))
            .ReturnsAsync([]);

        Assert.Empty(await _service.GetAllAsync(null, "en", cancellationToken));
    }

    #endregion

    #region GetByIdAsync

    // Success case: verifies the requested language selects the matching translated name.
    [Theory]
    [InlineData("en", "Home")]
    [InlineData("fr", "Domicile")]
    [InlineData("ar", "المنزل")]
    public async Task GetByIdAsync_ReturnsAddressTypeWithRequestedTranslation(string languageId, string expectedName)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = new AddressTypeResponse { Id = AddressTypeId, IsNaturalPersonAddressType = true, Name = expectedName };
        _repository.Setup(repository => repository.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(AddressTypeId, languageId, cancellationToken))
            .ReturnsAsync(response);

        Assert.Same(response, await _service.GetByIdAsync(AddressTypeId, languageId, cancellationToken));
        _repository.Verify(repository => repository.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(AddressTypeId, languageId, cancellationToken), Times.Once);
    }

    // Failure case: verifies a missing or filtered-out deleted type produces not found.
    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _repository.Setup(repository => repository.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(AddressTypeId, "en", cancellationToken))
            .ReturnsAsync((AddressTypeResponse?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(AddressTypeId, "en", cancellationToken));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    #endregion

    #region CreateAsync

    // Success case: verifies each permitted availability combination is mapped and saved once.
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task CreateAsync_MapsAddsSavesAndReturnsResponse(bool naturalPerson, bool organisation)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new AddressTypeRequest { IsNaturalPersonAddressType = naturalPerson, IsOrganisationAddressType = organisation };
        var entity = new AddressType { IsNaturalPersonAddressType = naturalPerson, IsOrganisationAddressType = organisation };
        var created = new AddressType { Id = AddressTypeId, IsNaturalPersonAddressType = naturalPerson, IsOrganisationAddressType = organisation };
        var response = new AddressTypeResponse { Id = AddressTypeId, IsNaturalPersonAddressType = naturalPerson, IsOrganisationAddressType = organisation };
        _mapper.Setup(mapper => mapper.Map<AddressType>(request)).Returns(entity);
        _repository.Setup(repository => repository.AddAsync(entity, cancellationToken)).ReturnsAsync(created);
        _mapper.Setup(mapper => mapper.Map<AddressTypeResponse>(created)).Returns(response);

        Assert.Same(response, await _service.CreateAsync(request, cancellationToken));
        _repository.Verify(repository => repository.AddAsync(entity, cancellationToken), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(cancellationToken), Times.Once);
    }

    // Failure case: verifies a type unavailable to both owners is rejected before writing.
    [Fact]
    public async Task CreateAsync_WhenNoOwnerIsAllowed_ThrowsBadRequestWithoutSaving()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new AddressTypeRequest();
        _mapper.Setup(mapper => mapper.Map<AddressType>(request)).Returns(new AddressType());

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.CreateAsync(request, cancellationToken));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<AddressType>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies valid owner availability changes are mapped and saved once.
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task UpdateAsync_MapsChangesAndSaves(bool naturalPerson, bool organisation)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var entity = new AddressType { Id = AddressTypeId, IsNaturalPersonAddressType = true };
        var request = new UpdateAddressTypeRequest { IsNaturalPersonAddressType = naturalPerson, IsOrganisationAddressType = organisation };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, cancellationToken)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map(request, entity)).Callback(() =>
        {
            entity.IsNaturalPersonAddressType = naturalPerson;
            entity.IsOrganisationAddressType = organisation;
        }).Returns(entity);
        _repository.Setup(repository => repository.UpdateAsync(entity, cancellationToken)).ReturnsAsync(entity);

        await _service.UpdateAsync(AddressTypeId, request, cancellationToken);

        _repository.Verify(repository => repository.UpdateAsync(It.Is<AddressType>(type =>
            type.Id == AddressTypeId && type.IsNaturalPersonAddressType == naturalPerson &&
            type.IsOrganisationAddressType == organisation), cancellationToken), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(cancellationToken), Times.Once);
    }

    // Failure case: verifies invalid availability is rejected without modifying the tracked type.
    [Fact]
    public async Task UpdateAsync_WhenNoOwnerIsAllowed_ThrowsBadRequestWithoutSaving()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var entity = new AddressType { Id = AddressTypeId, IsNaturalPersonAddressType = true };
        var request = new UpdateAddressTypeRequest();
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, cancellationToken)).ReturnsAsync(entity);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(AddressTypeId, request, cancellationToken));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.True(entity.IsNaturalPersonAddressType);
        _mapper.Verify(mapper => mapper.Map(request, entity), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<AddressType>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // Failure case: verifies an unknown or deleted type is not updated or saved.
    [Fact]
    public async Task UpdateAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new UpdateAddressTypeRequest { IsNaturalPersonAddressType = true };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, cancellationToken))
            .ReturnsAsync((AddressType?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(AddressTypeId, request, cancellationToken));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<AddressType>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion

    #region RemoveAsync

    // Success case: verifies the type is removed through its repository without deleting owned addresses.
    [Fact]
    public async Task RemoveAsync_RemovesTypeAndSavesWithoutRemovingAddresses()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var entity = new AddressType { Id = AddressTypeId, IsNaturalPersonAddressType = true };
        var addresses = new Mock<IAddressRepository>(MockBehavior.Strict);
        _unitOfWork.SetupGet(work => work.Address).Returns(addresses.Object);
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, cancellationToken)).ReturnsAsync(entity);
        _repository.Setup(repository => repository.RemoveAsync(entity, cancellationToken)).Returns(Task.CompletedTask);

        await _service.RemoveAsync(AddressTypeId, cancellationToken);

        _repository.Verify(repository => repository.RemoveAsync(entity, cancellationToken), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(cancellationToken), Times.Once);
        addresses.Verify(repository => repository.RemoveAsync(It.IsAny<Address>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // Failure case: verifies removal of an unknown or deleted type does not commit.
    [Fact]
    public async Task RemoveAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(AddressTypeId, cancellationToken))
            .ReturnsAsync((AddressType?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(AddressTypeId, cancellationToken));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _repository.Verify(repository => repository.RemoveAsync(It.IsAny<AddressType>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    #endregion
}
