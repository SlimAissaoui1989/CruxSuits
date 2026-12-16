using AutoMapper;
using CruxIT.Library;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Moq;
using Xunit;
using CruxSuits.Services.Shared.ServiceClients;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class NaturalPersonServiceTests
{
    private readonly Mock<INaturalPersonRepository> _repository = new();
    private readonly Mock<IPersonUnitOfWork> _unitOfWork = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IReferenceDatasClient> _referenceDatasClient = new();
    private readonly NaturalPersonService _service;
    private readonly Guid _id = Guid.NewGuid();

    public NaturalPersonServiceTests()
    {
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.NaturalPerson).Returns(_repository.Object);
        _service = new NaturalPersonService(_unitOfWork.Object, _mapper.Object, _referenceDatasClient.Object);
    }

    #region GetAllAsync

    // Success case: verifies GetAllAsync returns the people supplied by the repository;
    // A pass confirms the expected repository interaction;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAllAsync_ReturnsRepositoryProjection()
    {
        using var cancellation = new CancellationTokenSource();
        var people = new List<NaturalPersonResponse> { new() { Id = _id } };
        _repository.Setup(repository => repository.GetAllAsync<NaturalPersonResponse>(null, cancellation.Token))
            .ReturnsAsync(people);

        Assert.Same(people, await _service.GetAllAsync(cancellation.Token));
    }

    #endregion

    #region GetByIdAsync

    // Success case: verifies GetByIdAsync returns the person supplied by the repository;
    // A pass confirms the expected repository interaction;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetByIdAsync_ReturnsRepositoryProjection()
    {
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPersonResponse { Id = _id };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync<NaturalPersonResponse>(_id, cancellation.Token))
            .ReturnsAsync(person);

        Assert.Same(person, await _service.GetByIdAsync(_id, cancellation.Token));
    }

    // Failure case: verifies GetByIdAsync throws not found for an unknown person;
    // A pass confirms the missing case is handled;
    // Failure means the missing case was mishandled.
    [Fact]
    public async Task GetByIdAsync_WhenMissing_ThrowsNotFound()
    {
        using var cancellation = new CancellationTokenSource();
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync<NaturalPersonResponse>(_id, cancellation.Token))
            .ReturnsAsync((NaturalPersonResponse?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.GetByIdAsync(_id, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
    }

    #endregion

    #region CreateAsync

    // Success case: verifies CreateAsync maps, adds, saves, and returns the new person;
    // A pass confirms the expected repository interaction;
    // Failure signals a behavior regression.
    [Fact]
    public async Task CreateAsync_AddsPersonAndSaves()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new NaturalPersonRequest { FirstName = "Élodie", LastName = "De Martin" };
        var entity = new NaturalPerson { Id = _id, FirstName = request.FirstName, LastName = request.LastName };
        var response = new NaturalPersonResponse { Id = _id, FirstName = entity.FirstName, LastName = entity.LastName };
        _mapper.Setup(mapper => mapper.Map<NaturalPerson>(request)).Returns(entity);
        _repository.Setup(repository => repository.AddAsync(entity, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<NaturalPersonResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.CreateAsync(request, cancellation.Token));

        _repository.Verify(repository => repository.AddAsync(entity, cancellation.Token), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies UpdateAsync maps, updates, saves, and returns the existing person;
    // A pass confirms the expected repository interaction;
    // Failure signals a behavior regression.
    [Fact]
    public async Task UpdateAsync_UpdatesExistingPersonAndSaves()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateNaturalPersonRequest { FirstName = "Emma", LastName = "Bernard" };
        var entity = new NaturalPerson { Id = _id, FirstName = "Alice", LastName = "Martin" };
        var response = new NaturalPersonResponse { Id = _id, FirstName = request.FirstName, LastName = request.LastName };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map(request, entity)).Returns(() =>
        {
            entity.FirstName = request.FirstName;
            entity.LastName = request.LastName;
            return entity;
        });
        _repository.Setup(repository => repository.UpdateAsync(entity, cancellation.Token)).ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<NaturalPersonResponse>(entity)).Returns(response);

        Assert.Same(response, await _service.UpdateAsync(_id, request, cancellation.Token));

        _repository.Verify(repository => repository.UpdateAsync(
            It.Is<NaturalPerson>(person => person.Id == _id && person.FirstName == request.FirstName &&
                person.LastName == request.LastName), cancellation.Token), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    // Failure case: verifies UpdateAsync throws not found without updating or saving;
    // A pass confirms the missing case is handled;
    // Failure means the missing case was mishandled.
    [Fact]
    public async Task UpdateAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        using var cancellation = new CancellationTokenSource();
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token))
            .ReturnsAsync((NaturalPerson?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(
            _id, new UpdateNaturalPersonRequest { FirstName = "Emma", LastName = "Bernard" }, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<NaturalPerson>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    #endregion

    #region ReferenceIdValidation

    [Fact]
    public async Task UpdateAsync_InvalidBirthDate_DoesNotMutateTrackedPerson()
    {
        var originalBirthDate = new DateOnly(1990, 1, 1);
        var person = new NaturalPerson
        {
            Id = _id,
            FirstName = "Alice",
            LastName = "Martin",
            BirthDate = originalBirthDate,
            NationalityId = "TN"
        };
        var request = new UpdateNaturalPersonRequest
        {
            FirstName = "Changed",
            LastName = "Name",
            BirthDate = DateOnly.FromDateTime(DateTime.UtcNow)
        };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, CancellationToken.None))
            .ReturnsAsync(person);

        var exception = await Assert.ThrowsAsync<CxException>(() =>
            _service.UpdateAsync(_id, request, CancellationToken.None));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Equal("Alice", person.FirstName);
        Assert.Equal("Martin", person.LastName);
        Assert.Equal(originalBirthDate, person.BirthDate);
        Assert.Equal("TN", person.NationalityId);
        _mapper.Verify(mapper => mapper.Map(request, person), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<NaturalPerson>(), CancellationToken.None), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateOrUpdate_WhenBirthDateIsToday_RejectsWithoutSaving(bool update)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var person = new NaturalPerson { Id = _id, FirstName = "Alice", LastName = "Martin", BirthDate = today };
        var createRequest = new NaturalPersonRequest { FirstName = "Alice", LastName = "Martin" };
        var updateRequest = new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin", BirthDate = today };
        _mapper.Setup(mapper => mapper.Map<NaturalPerson>(createRequest)).Returns(person);
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, CancellationToken.None)).ReturnsAsync(person);

        var exception = await Assert.ThrowsAsync<CxException>(() => update
            ? _service.UpdateAsync(_id, updateRequest, CancellationToken.None)
            : _service.CreateAsync(createRequest, CancellationToken.None));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<NaturalPerson>(), CancellationToken.None), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<NaturalPerson>(), CancellationToken.None), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // Failure case: verifies an unknown nationality or birth locality prevents a write.
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task CreateOrUpdate_WhenReferenceIsMissing_ThrowsBadRequestWithoutWriting(bool update, bool countryExists)
    {
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPerson { Id = _id, FirstName = "Alice", LastName = "Martin" };
        var request = new NaturalPersonRequest { FirstName = "Alice", LastName = "Martin", NationalityId = "TN", BirthLocalityId = "TN-TU-BRD" };
        var updateRequest = new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin", NationalityId = "TN", BirthLocalityId = "TN-TU-BRD" };
        _mapper.Setup(mapper => mapper.Map<NaturalPerson>(request)).Returns(person);
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(person);
        _referenceDatasClient.Setup(client => client.CountryExistsAsync("TN", cancellation.Token)).ReturnsAsync(countryExists);
        _referenceDatasClient.Setup(client => client.LocalityExistsAsync("TN-TU-BRD", cancellation.Token)).ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<CxException>(() => update
            ? _service.UpdateAsync(_id, updateRequest, cancellation.Token)
            : _service.CreateAsync(request, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _referenceDatasClient.Verify(client => client.CountryExistsAsync("TN", cancellation.Token), Times.Once);
        _referenceDatasClient.Verify(client => client.LocalityExistsAsync("TN-TU-BRD", cancellation.Token),
            countryExists ? Times.Once() : Times.Never());
        _repository.Verify(repository => repository.AddAsync(It.IsAny<NaturalPerson>(), cancellation.Token), Times.Never);
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<NaturalPerson>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    // Success case: verifies a write proceeds when both reference IDs exist.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateOrUpdate_WhenReferencesExist_WritesPerson(bool update)
    {
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPerson { Id = _id, FirstName = "Alice", LastName = "Martin" };
        var request = new NaturalPersonRequest { FirstName = "Alice", LastName = "Martin", NationalityId = "TN", BirthLocalityId = "TN-TU-BRD" };
        var updateRequest = new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin", NationalityId = "TN", BirthLocalityId = "TN-TU-BRD" };
        _mapper.Setup(mapper => mapper.Map<NaturalPerson>(request)).Returns(person);
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(person);
        _repository.Setup(repository => repository.AddAsync(person, cancellation.Token)).ReturnsAsync(person);
        _repository.Setup(repository => repository.UpdateAsync(person, cancellation.Token)).ReturnsAsync(person);
        _referenceDatasClient.Setup(client => client.CountryExistsAsync("TN", cancellation.Token)).ReturnsAsync(true);
        _referenceDatasClient.Setup(client => client.LocalityExistsAsync("TN-TU-BRD", cancellation.Token)).ReturnsAsync(true);

        if (update)
            await _service.UpdateAsync(_id, updateRequest, cancellation.Token);
        else
            await _service.CreateAsync(request, cancellation.Token);

        _referenceDatasClient.Verify(client => client.CountryExistsAsync("TN", cancellation.Token), Times.Once);
        _referenceDatasClient.Verify(client => client.LocalityExistsAsync("TN-TU-BRD", cancellation.Token), Times.Once);
        _repository.Verify(repository => repository.AddAsync(person, cancellation.Token), update ? Times.Never() : Times.Once());
        _repository.Verify(repository => repository.UpdateAsync(person, cancellation.Token), update ? Times.Once() : Times.Never());
    }

    // Failure case: verifies an unavailable lookup prevents creation.
    [Fact]
    public async Task CreateAsync_WhenLookupFails_DoesNotWrite()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new NaturalPersonRequest { FirstName = "Alice", LastName = "Martin", NationalityId = "TN" };
        _mapper.Setup(mapper => mapper.Map<NaturalPerson>(request)).Returns(new NaturalPerson());
        _referenceDatasClient.Setup(client => client.CountryExistsAsync("TN", cancellation.Token))
            .ThrowsAsync(new HttpRequestException());

        await Assert.ThrowsAsync<HttpRequestException>(() => _service.CreateAsync(request, cancellation.Token));

        _referenceDatasClient.Verify(client => client.LocalityExistsAsync(It.IsAny<string>(), cancellation.Token), Times.Never);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<NaturalPerson>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    #endregion

    #region RemoveAsync

    // Success case: verifies RemoveAsync removes the existing person and saves;
    // A pass confirms the expected repository interaction;
    // Failure signals a behavior regression.
    [Fact]
    public async Task RemoveAsync_RemovesExistingPersonAndSaves()
    {
        using var cancellation = new CancellationTokenSource();
        var entity = new NaturalPerson { Id = _id };
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token)).ReturnsAsync(entity);

        await _service.RemoveAsync(_id, cancellation.Token);

        _repository.Verify(repository => repository.RemoveAsync(entity, cancellation.Token), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Once);
    }

    // Failure case: verifies RemoveAsync throws not found without removing or saving;
    // A pass confirms the missing case is handled;
    // Failure means the missing case was mishandled.
    [Fact]
    public async Task RemoveAsync_WhenMissing_ThrowsNotFoundWithoutSaving()
    {
        using var cancellation = new CancellationTokenSource();
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_id, cancellation.Token))
            .ReturnsAsync((NaturalPerson?)null);

        var exception = await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(_id, cancellation.Token));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _repository.Verify(repository => repository.RemoveAsync(It.IsAny<NaturalPerson>(), cancellation.Token), Times.Never);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(cancellation.Token), Times.Never);
    }

    #endregion
}
