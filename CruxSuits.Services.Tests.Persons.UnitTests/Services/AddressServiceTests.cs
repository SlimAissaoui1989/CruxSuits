using System.Linq.Expressions;
using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.ServiceClients;
using CruxSuits.Shared.DTOs.Persons.Address;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Services;

public sealed class AddressServiceTests
{
    private const int AddressId = 12;
    private readonly Guid _ownerId = Guid.NewGuid();
    private readonly Mock<IPersonUnitOfWork> _unitOfWork = new();
    private readonly Mock<IAddressRepository> _addresses = new();
    private readonly Mock<IAddressTypeRepository> _types = new();
    private readonly Mock<INaturalPersonRepository> _persons = new();
    private readonly Mock<IOrganisationRepository> _organisations = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IReferenceDatasClient> _referenceDatas = new();
    private const string LocalityId = "TN-TU-BRD";
    private readonly AddressService _service;

    public AddressServiceTests()
    {
        _unitOfWork.SetupGet(work => work.Address).Returns(_addresses.Object);
        _unitOfWork.SetupGet(work => work.AddressType).Returns(_types.Object);
        _unitOfWork.SetupGet(work => work.NaturalPerson).Returns(_persons.Object);
        _unitOfWork.SetupGet(work => work.Organisation).Returns(_organisations.Object);
        _referenceDatas.Setup(client => client.LocalityExistsAsync(LocalityId, CancellationToken.None)).ReturnsAsync(true);
        _referenceDatas.Setup(client => client.GetLocalityNameAsync(LocalityId, "fr", CancellationToken.None)).ReturnsAsync("Le Bardo");
        _service = new AddressService(_unitOfWork.Object, _mapper.Object, _referenceDatas.Object);
    }

    #region GetAllAsync

    // Success case: verifies the list filters by owner and permits an empty result.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAllAsync_ReturnsOnlyRequestedOwnersAddresses(bool empty)
    {
        var owner = SetupOwner("Persons");
        var other = new NaturalPerson { Id = Guid.NewGuid() };
        var ownAddress = new Address { Id = AddressId, PersonBaseId = owner.Id };
        var otherAddress = new Address { Id = 13, PersonBaseId = other.Id };
        Address[] rows = empty ? [otherAddress] : [ownAddress, otherAddress];
        _addresses.Setup(repository => repository.GetAllForOwnerAsync<AddressResponse>(
                _ownerId, CancellationToken.None))
            .ReturnsAsync(rows.Where(address => address.PersonBaseId == _ownerId)
                .Select(address => new AddressResponse { Id = address.Id, LocalityId = LocalityId }).ToList());

        var result = await _service.GetAllAsync("Persons", _ownerId, "fr", CancellationToken.None);

        Assert.Equal(empty ? Array.Empty<int>() : [AddressId], result.Select(address => address.Id));
        _addresses.Verify(repository => repository.GetAllForOwnerAsync<AddressResponse>(
            _ownerId, CancellationToken.None), Times.Once);
    }

    [Theory]
    [InlineData("Le Bardo")]
    [InlineData(null)]
    public async Task GetAllAsync_ReusesLocalityLookupForMatchingIds(string? localityName)
    {
        SetupOwner("Persons");
        var addresses = new List<AddressResponse>
        {
            new() { Id = 1, LocalityId = LocalityId },
            new() { Id = 2, LocalityId = LocalityId.ToLowerInvariant() }
        };
        _addresses.Setup(repository => repository.GetAllForOwnerAsync<AddressResponse>(_ownerId, CancellationToken.None))
            .ReturnsAsync(addresses);
        _referenceDatas.Setup(client => client.GetLocalityNameAsync(LocalityId, "fr", CancellationToken.None))
            .ReturnsAsync(localityName);

        var result = await _service.GetAllAsync("Persons", _ownerId, "fr", CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.All(result, address => Assert.Equal(localityName, address.LocalityName));
        _referenceDatas.Verify(client => client.GetLocalityNameAsync(
            It.IsAny<string>(), "fr", CancellationToken.None), Times.Once);
    }

    #endregion

    #region GetByIdAsync

    // Success case: verifies an address owned by the requested organisation can be read.
    [Fact]
    public async Task GetByIdAsync_ReturnsOwnedAddress()
    {
        var entity = SetupAddress(SetupOwner("Organisations"));
        var response = new AddressResponse { Id = AddressId, LocalityId = LocalityId };
        _mapper.Setup(mapper => mapper.Map<AddressResponse>(entity)).Returns(response);

        Assert.Equal(response with { LocalityName = "Le Bardo" },
            await _service.GetByIdAsync("Organisations", _ownerId, AddressId, "fr", CancellationToken.None));
    }

    #endregion

    #region CreateAsync

    [Fact]
    public async Task CreateAsync_LocalityNameLookupFailure_DoesNotStageAddress()
    {
        SetupOwner("Persons");
        SetupAddressType("Persons", allowed: true);
        var request = new AddressRequest { AddressTypeId = 4, LocalityId = LocalityId };
        var entity = new Address();
        _mapper.Setup(mapper => mapper.Map<Address>(request)).Returns(entity);
        _mapper.Setup(mapper => mapper.Map<AddressResponse>(entity))
            .Returns(new AddressResponse { LocalityId = LocalityId });
        _referenceDatas.Setup(client => client.GetLocalityNameAsync(LocalityId, "fr", CancellationToken.None))
            .ThrowsAsync(new HttpRequestException("Reference Data unavailable"));

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            _service.CreateAsync("Persons", _ownerId, request, "fr", CancellationToken.None));

        _addresses.Verify(repository => repository.AddAsync(It.IsAny<Address>(), CancellationToken.None), Times.Never);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CommitFailure_DoesNotReturnSuccess()
    {
        SetupOwner("Persons");
        SetupAddressType("Persons", allowed: true);
        var request = new AddressRequest { AddressTypeId = 4, LocalityId = LocalityId };
        var entity = new Address();
        _mapper.Setup(mapper => mapper.Map<Address>(request)).Returns(entity);
        _mapper.Setup(mapper => mapper.Map<AddressResponse>(entity))
            .Returns(new AddressResponse { LocalityId = LocalityId });
        _addresses.Setup(repository => repository.AddAsync(entity, CancellationToken.None)).ReturnsAsync(entity);
        _unitOfWork.Setup(work => work.SaveChangesAsync(CancellationToken.None))
            .ThrowsAsync(new InvalidOperationException("Commit failed"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreateAsync("Persons", _ownerId, request, "fr", CancellationToken.None));

        _addresses.Verify(repository => repository.AddAsync(entity, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    // Success case: verifies the new address is attached to the requested owner and saved.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task CreateAsync_AttachesAddressToOwnerAndSaves(string ownerType)
    {
        var owner = SetupOwner(ownerType);
        SetupAddressType(ownerType, allowed: true);
        var request = new AddressRequest { AddressTypeId = 4, LocalityId = LocalityId };
        var entity = new Address { Id = AddressId };
        var response = new AddressResponse { Id = AddressId, LocalityId = LocalityId };
        _mapper.Setup(mapper => mapper.Map<Address>(request)).Returns(entity);
        _mapper.Setup(mapper => mapper.Map<AddressResponse>(entity)).Returns(response);
        _addresses.Setup(repository => repository.AddAsync(entity, CancellationToken.None)).ReturnsAsync(entity);

        Assert.Equal(response with { LocalityName = "Le Bardo" },
            await _service.CreateAsync(ownerType, _ownerId, request, "fr", CancellationToken.None));

        Assert.Equal(owner.Id, entity.PersonBaseId);
        _addresses.Verify(repository => repository.AddAsync(entity, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies the changes are applied to the owned address and saved.
    [Fact]
    public async Task UpdateAsync_MapsAndSavesChanges()
    {
        var entity = SetupAddress(SetupOwner("Persons"));
        SetupAddressType("Persons", allowed: true);
        var request = new UpdateAddressRequest { AddressString = "24 Main Street", AddressTypeId = 4, LocalityId = LocalityId };
        _addresses.Setup(repository => repository.UpdateAsync(entity, CancellationToken.None)).ReturnsAsync(entity);

        await _service.UpdateAsync("Persons", _ownerId, AddressId, request, CancellationToken.None);

        _mapper.Verify(mapper => mapper.Map(request, entity), Times.Once);
        _addresses.Verify(repository => repository.UpdateAsync(entity, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    #endregion

    #region RemoveAsync

    // Success case: verifies the owned address is removed and the change is saved.
    [Fact]
    public async Task RemoveAsync_RemovesOwnedAddressAndSaves()
    {
        var entity = SetupAddress(SetupOwner("Organisations"));

        await _service.RemoveAsync("Organisations", _ownerId, AddressId, CancellationToken.None);

        _addresses.Verify(repository => repository.RemoveAsync(entity, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    #endregion

    #region Validation

    // Failure case: verifies an unknown locality blocks create and update before a write.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UnknownLocality_ThrowsBadRequestWithoutSaving(bool update)
    {
        const string unknownLocality = "TN-TU-ZZZ";
        SetupAddress(SetupOwner("Persons"));
        SetupAddressType("Persons", allowed: true);
        _referenceDatas.Setup(client => client.LocalityExistsAsync(unknownLocality, CancellationToken.None))
            .ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<CxException>(() => update
            ? _service.UpdateAsync("Persons", _ownerId, AddressId,
                new UpdateAddressRequest { AddressTypeId = 4, LocalityId = unknownLocality }, CancellationToken.None)
            : _service.CreateAsync("Persons", _ownerId,
                new AddressRequest { AddressTypeId = 4, LocalityId = unknownLocality }, "fr", CancellationToken.None));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // Failure case: verifies every operation requires an existing owner of the requested type.
    [Theory]
    [InlineData("GetAll")]
    [InlineData("GetById")]
    [InlineData("Create")]
    [InlineData("Update")]
    [InlineData("Remove")]
    public async Task UnknownOwner_ThrowsNotFound(string operation)
    {
        var exception = await Assert.ThrowsAsync<CxException>(() => ExecuteAsync(operation, "Persons"));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // Failure case: verifies missing addresses and addresses owned by someone else return not found.
    [Theory]
    [InlineData("GetById", false)]
    [InlineData("GetById", true)]
    [InlineData("Update", false)]
    [InlineData("Update", true)]
    [InlineData("Remove", false)]
    [InlineData("Remove", true)]
    public async Task MissingOrUnownedAddress_ThrowsNotFound(string operation, bool belongsToAnotherOwner)
    {
        SetupOwner("Persons");
        if (belongsToAnotherOwner)
            SetupAddress(new Organisation { Id = Guid.NewGuid() });

        var exception = await Assert.ThrowsAsync<CxException>(() => ExecuteAsync(operation, "Persons"));

        Assert.Equal(CxHttpStatusCode.NotFound, exception.StatusCode);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // Failure case: verifies both owner types reject unknown and incompatible address types.
    [Theory]
    [InlineData("Create", "Persons", false)]
    [InlineData("Create", "Persons", true)]
    [InlineData("Create", "Organisations", false)]
    [InlineData("Create", "Organisations", true)]
    [InlineData("Update", "Persons", false)]
    [InlineData("Update", "Persons", true)]
    [InlineData("Update", "Organisations", false)]
    [InlineData("Update", "Organisations", true)]
    public async Task InvalidAddressType_ThrowsBadRequest(string operation, string ownerType, bool incompatible)
    {
        SetupAddress(SetupOwner(ownerType));
        if (incompatible)
            SetupAddressType(ownerType, allowed: false);

        var exception = await Assert.ThrowsAsync<CxException>(() => ExecuteAsync(operation, ownerType));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    [Theory]
    [InlineData("Create", "Persons")]
    [InlineData("Create", "Organisations")]
    [InlineData("Update", "Persons")]
    [InlineData("Update", "Organisations")]
    public async Task DeletedAddressType_IsUnavailableForNewAssignments(string operation, string ownerType)
    {
        SetupAddress(SetupOwner(ownerType));
        var type = new AddressType
        {
            Id = 4,
            IsNaturalPersonAddressType = true,
            IsOrganisationAddressType = true,
            IsDeleted = true
        };
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(4, CancellationToken.None))
            .ReturnsAsync(type);

        var exception = await Assert.ThrowsAsync<CxException>(() => ExecuteAsync(operation, ownerType));

        Assert.Equal(CxHttpStatusCode.BadRequest, exception.StatusCode);
        _unitOfWork.Verify(work => work.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    #endregion

    private Task ExecuteAsync(string operation, string ownerType) => operation switch
    {
        "GetAll" => _service.GetAllAsync(ownerType, _ownerId, "fr", CancellationToken.None),
        "GetById" => _service.GetByIdAsync(ownerType, _ownerId, AddressId, "fr", CancellationToken.None),
        "Create" => _service.CreateAsync(ownerType, _ownerId, new AddressRequest { AddressTypeId = 4 }, "fr", CancellationToken.None),
        "Update" => _service.UpdateAsync(ownerType, _ownerId, AddressId, new UpdateAddressRequest { AddressTypeId = 4 }, CancellationToken.None),
        "Remove" => _service.RemoveAsync(ownerType, _ownerId, AddressId, CancellationToken.None),
        _ => throw new ArgumentOutOfRangeException(nameof(operation))
    };

    private PersonBase SetupOwner(string ownerType)
    {
        if (ownerType == "Persons")
        {
            var person = new NaturalPerson { Id = _ownerId };
            _persons.Setup(repository => repository.GetByIdOrDefaultAsync(_ownerId, CancellationToken.None)).ReturnsAsync(person);
            return person;
        }

        var organisation = new Organisation { Id = _ownerId };
        _organisations.Setup(repository => repository.GetByIdOrDefaultAsync(_ownerId, CancellationToken.None)).ReturnsAsync(organisation);
        return organisation;
    }

    private Address SetupAddress(PersonBase owner)
    {
        var address = new Address { Id = AddressId, PersonBaseId = owner.Id };
        _addresses.Setup(repository => repository.GetByIdOrDefaultAsync(AddressId, CancellationToken.None)).ReturnsAsync(address);
        return address;
    }

    private void SetupAddressType(string ownerType, bool allowed)
    {
        var type = new AddressType
        {
            Id = 4,
            IsNaturalPersonAddressType = (ownerType == "Persons") == allowed,
            IsOrganisationAddressType = (ownerType == "Organisations") == allowed
        };
        _types.Setup(repository => repository.GetByIdOrDefaultAsync(4, CancellationToken.None)).ReturnsAsync(type);
    }
}
