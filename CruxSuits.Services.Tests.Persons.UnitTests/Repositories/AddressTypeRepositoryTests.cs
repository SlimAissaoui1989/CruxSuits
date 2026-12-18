using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Profiles;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Repositories;

public sealed class AddressTypeRepositoryTests
{
    #region GetAllLocalizedAsync

    // Success case: verifies the query projects the requested translation and filters active types by owner eligibility.
    [Fact]
    public async Task GetAllLocalizedAsync_ReturnsMatchingTypesAndRequestedNames()
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repository = CreateRepository(context);

        var types = await repository.GetAllLocalizedAsync<AddressTypeResponse>(
            type => type.IsNaturalPersonAddressType, "fr", TestContext.Current.CancellationToken);

        Assert.Equal([1, 3], types.Select(type => type.Id).OrderBy(id => id));
        Assert.Equal("Domicile", Assert.Single(types, type => type.Id == 1).Name);
        Assert.Null(Assert.Single(types, type => type.Id == 3).Name);
    }

    #endregion

    #region GetByIdOrDefaultLocalizedAsync

    // Success case: verifies the projection selects the correct language for the requested type.
    [Theory]
    [InlineData("en", "Home")]
    [InlineData("fr", "Domicile")]
    [InlineData("ar", "المنزل")]
    [InlineData("de", null)]
    public async Task GetByIdOrDefaultLocalizedAsync_ReturnsRequestedTranslation(string languageId, string? expectedName)
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repository = CreateRepository(context);

        var type = await repository.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(1, languageId, TestContext.Current.CancellationToken);

        Assert.NotNull(type);
        Assert.Equal(1, type.Id);
        Assert.Equal(expectedName, type.Name);
    }

    // Failure case: verifies unknown and deleted types are not projected.
    [Theory]
    [InlineData(4)]
    [InlineData(999)]
    public async Task GetByIdOrDefaultLocalizedAsync_WhenTypeIsNotActive_ReturnsNull(int id)
    {
        await using var context = CreateContext();
        await SeedAsync(context);
        var repository = CreateRepository(context);

        Assert.Null(await repository.GetByIdOrDefaultLocalizedAsync<AddressTypeResponse>(id, "en", TestContext.Current.CancellationToken));
    }

    #endregion

    private static PersonContext CreateContext() => new(new DbContextOptionsBuilder<PersonContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
        .Options);

    private static AddressTypeRepository CreateRepository(PersonContext context)
    {
        var unitOfWork = new Mock<IPersonUnitOfWork>();
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.Trace).Returns(Mock.Of<ITraceRepository>());
        unitOfWork.SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.Setup(work => work.Set<AddressType>()).Returns(context.AddressTypes);
        var mapper = new MapperConfiguration(config => config.AddProfile<AddressTypeProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        return new AddressTypeRepository(unitOfWork.Object, mapper);
    }

    private static async Task SeedAsync(PersonContext context)
    {
        context.AddressTypes.AddRange(
            new AddressType { Id = 1, IsNaturalPersonAddressType = true },
            new AddressType { Id = 2, IsOrganisationAddressType = true },
            new AddressType { Id = 3, IsNaturalPersonAddressType = true, IsOrganisationAddressType = true },
            new AddressType { Id = 4, IsNaturalPersonAddressType = true, IsDeleted = true });
        context.AddressTypeNames.AddRange(
            new AddressTypeName { Id = 1, AddressTypeId = 1, LanguageId = "en", Name = "Home" },
            new AddressTypeName { Id = 2, AddressTypeId = 1, LanguageId = "fr", Name = "Domicile" },
            new AddressTypeName { Id = 3, AddressTypeId = 1, LanguageId = "ar", Name = "المنزل" },
            new AddressTypeName { Id = 4, AddressTypeId = 2, LanguageId = "fr", Name = "Bureau" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
