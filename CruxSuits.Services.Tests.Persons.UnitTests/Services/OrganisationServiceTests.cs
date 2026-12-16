using AutoMapper;
using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class OrganisationServiceTests
{
    private readonly Mock<IOrganisationRepository> _repository = new();
    private readonly Mock<IPersonUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly OrganisationService _service;
    private readonly Guid _id = Guid.NewGuid();

    public OrganisationServiceTests()
    {
        _unitOfWork.SetupGet(work => work.Organisation).Returns(_repository.Object);
        _service = new OrganisationService(_unitOfWork.Object, _mapper.Object);
    }

    #region GetAllAsync

    // Success case: verifies GetAllAsync returns the organisations projected by the repository.
    [Fact]
    public async Task GetAllAsync_ReturnsRepositoryProjection()
    {
        using var cancellation = new CancellationTokenSource();
        var organisations = new List<OrganisationResponse> { new() { Id = _id, DisplayName = "Northwind Group" } };
        _repository.Setup(value => value.GetAllAsync<OrganisationResponse>(null, cancellation.Token)).ReturnsAsync(organisations);

        Assert.Same(organisations, await _service.GetAllAsync(cancellation.Token));
        _repository.Verify(value => value.GetAllAsync<OrganisationResponse>(null, cancellation.Token), Times.Once);
    }

    #endregion

    #region GetByIdAsync

    // Success case: verifies GetByIdAsync returns the organisation projection when found.
    [Fact]
    public async Task GetByIdAsync_ReturnsRepositoryProjection()
    {
        using var cancellation = new CancellationTokenSource();
        var organisation = new OrganisationResponse { Id = _id, DisplayName = "Northwind Group" };
        _repository.Setup(value => value.GetByIdOrDefaultAsync<OrganisationResponse>(_id, cancellation.Token)).ReturnsAsync(organisation);

        Assert.Same(organisation, await _service.GetByIdAsync(_id, cancellation.Token));
    }

    // Failure case: verifies GetByIdAsync throws not found when no organisation is returned.
    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        _repository.Setup(value => value.GetByIdOrDefaultAsync<OrganisationResponse>(_id, CancellationToken.None))
            .ReturnsAsync((OrganisationResponse?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(_id, TestContext.Current.CancellationToken));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    #endregion

    #region CreateAsync

    // Success case: verifies CreateAsync maps, adds, saves, and returns the new organisation.
    [Fact]
    public async Task CreateAsync_MapsAddsSavesAndReturnsResponse()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new OrganisationRequest { DisplayName = "Northwind Group", AlternateName = "Northwind", OrganisationTypeId = 1 };
        var entity = new Organisation { Id = _id, DisplayName = request.DisplayName, AlternateName = request.AlternateName, OrganisationTypeId = request.OrganisationTypeId };
        var response = new OrganisationResponse { Id = _id, DisplayName = entity.DisplayName, AlternateName = entity.AlternateName };
        _mapper.Setup(value => value.Map<Organisation>(request)).Returns(entity);
        _repository.Setup(value => value.AddAsync(entity, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(value => value.Map<OrganisationResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.CreateAsync(request, cancellation.Token));
        _mapper.Verify(value => value.Map<Organisation>(request), Times.Once);
        _repository.Verify(value => value.AddAsync(entity, cancellation.Token), Times.Once);
        _unitOfWork.Verify(value => value.SaveChangesAsync(cancellation.Token), Times.Once);
        _mapper.Verify(value => value.Map<OrganisationResponse>(entity), Times.Once);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies UpdateAsync maps changes, updates, saves, and returns the organisation.
    [Fact]
    public async Task UpdateAsync_MapsUpdatesSavesAndReturnsResponse()
    {
        using var cancellation = new CancellationTokenSource();
        var entity = new Organisation { Id = _id, DisplayName = "Northwind Group", OrganisationTypeId = 1 };
        var request = new UpdateOrganisationRequest { DisplayName = "Northwind International", AlternateName = "Northwind", OrganisationTypeId = 1 };
        var response = new OrganisationResponse { Id = _id, DisplayName = request.DisplayName, AlternateName = request.AlternateName };
        _repository.Setup(value => value.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(value => value.Map(request, entity)).Callback(() =>
        {
            entity.DisplayName = request.DisplayName;
            entity.AlternateName = request.AlternateName;
            entity.OrganisationTypeId = request.OrganisationTypeId;
        });
        _repository.Setup(value => value.UpdateAsync(entity, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(value => value.Map<OrganisationResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.UpdateAsync(_id, request, cancellation.Token));
        _repository.Verify(value => value.UpdateAsync(It.Is<Organisation>(item =>
            item.Id == _id && item.DisplayName == request.DisplayName), cancellation.Token), Times.Once);
        _unitOfWork.Verify(value => value.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    // Failure case: verifies UpdateAsync does not map or save an unknown organisation.
    [Fact]
    public async Task UpdateAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateOrganisationRequest { DisplayName = "Northwind", OrganisationTypeId = 1 };
        _repository.Setup(value => value.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync((Organisation?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(_id, request, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _mapper.Verify(value => value.Map(It.IsAny<UpdateOrganisationRequest>(), It.IsAny<Organisation>()), Times.Never);
        _repository.Verify(value => value.UpdateAsync(It.IsAny<Organisation>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(value => value.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    #endregion

    #region RemoveAsync

    // Success case: verifies RemoveAsync removes the organisation and saves once.
    [Fact]
    public async Task RemoveAsync_RemovesExistingOrganisationAndSaves()
    {
        using var cancellation = new CancellationTokenSource();
        var entity = new Organisation { Id = _id, DisplayName = "Northwind Group" };
        _repository.Setup(value => value.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(entity);

        await _service.RemoveAsync(_id, cancellation.Token);

        _repository.Verify(value => value.RemoveAsync(entity, cancellation.Token), Times.Once);
        _unitOfWork.Verify(value => value.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    // Failure case: verifies RemoveAsync does not remove or save an unknown organisation.
    [Fact]
    public async Task RemoveAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        using var cancellation = new CancellationTokenSource();
        _repository.Setup(value => value.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync((Organisation?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(_id, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _repository.Verify(value => value.RemoveAsync(It.IsAny<Organisation>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(value => value.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    #endregion
}
