using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Shared.DTOs.Persons.Address;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Repositories;

public sealed class AddressRepositoryTests
{
    [Fact]
    public async Task GetAllForOwnerAsync_ExcludesOtherOwnersAddresses()
    {
        var options = new DbContextOptionsBuilder<PersonContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new PersonContext(options);
        var ownerId = Guid.NewGuid();
        context.Addresses.AddRange(
            new Address { Id = 1, PersonBaseId = ownerId, AddressString = "A", PostalCode = "1", LocalityId = "TN-TU-BRD" },
            new Address { Id = 2, PersonBaseId = Guid.NewGuid(), AddressString = "B", PostalCode = "2", LocalityId = "TN-TU-BRD" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var unitOfWork = new Mock<IPersonUnitOfWork>();
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.Trace).Returns(Mock.Of<ITraceRepository>());
        unitOfWork.SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.Setup(work => work.Set<Address>()).Returns(context.Addresses);
        var mapper = new MapperConfiguration(config => config.CreateMap<Address, AddressResponse>(),
            NullLoggerFactory.Instance).CreateMapper();
        var repository = new AddressRepository(unitOfWork.Object, mapper);

        var addresses = await repository.GetAllForOwnerAsync<AddressResponse>(
            ownerId, TestContext.Current.CancellationToken);

        Assert.Equal([1], addresses.Select(address => address.Id));
    }
}
