using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Profiles;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Repositories;

public sealed class BankAccountTypeRepositoryTests : IAsyncLifetime
{
    private readonly PersonContext _context = new(new DbContextOptionsBuilder<PersonContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
    private BankAccountTypeRepository _repository = null!;

    public async ValueTask InitializeAsync()
    {
        _context.Set<BankAccountType>().AddRange(
            new BankAccountType { Id = 1, IsNaturalPersonBankAccountType = true },
            new BankAccountType { Id = 2, IsOrganisationBankAccountType = true },
            new BankAccountType { Id = 3, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true },
            new BankAccountType { Id = 4, IsNaturalPersonBankAccountType = true, IsDeleted = true });
        _context.Set<BankAccountTypeName>().AddRange(
            new BankAccountTypeName { Id = 1, BankAccountTypeId = 1, LanguageId = "en", Name = "Current account" },
            new BankAccountTypeName { Id = 2, BankAccountTypeId = 1, LanguageId = "fr", Name = "Compte courant" });
        await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

        var work = new Mock<IPersonUnitOfWork>();
        work.As<IUnitOfWork>().SetupGet(value => value.DbContext).Returns(_context);
        work.As<IUnitOfWork>().SetupGet(value => value.Trace).Returns(Mock.Of<ITraceRepository>());
        work.SetupGet(value => value.DbContext).Returns(_context);
        work.Setup(value => value.Set<BankAccountType>()).Returns(_context.Set<BankAccountType>());
        var mapper = new MapperConfiguration(config => config.AddProfile<BankAccountTypeProfile>(),
            NullLoggerFactory.Instance).CreateMapper();
        _repository = new BankAccountTypeRepository(work.Object, mapper);
    }

    public ValueTask DisposeAsync() => _context.DisposeAsync();

    [Fact]
    public async Task GetAllLocalizedAsync_ReturnsMatchingActiveTypesAndRequestedNames()
    {
        var types = await _repository.GetAllLocalizedAsync<BankAccountTypeResponse>(
            type => type.IsNaturalPersonBankAccountType, "fr", TestContext.Current.CancellationToken);

        Assert.Equal([1, 3], types.Select(type => type.Id).Order());
        Assert.Equal("Compte courant", Assert.Single(types, type => type.Id == 1).Name);
        Assert.Null(Assert.Single(types, type => type.Id == 3).Name);
    }

    [Fact]
    public async Task GetAllLocalizedAsync_WhenNoPredicate_ExcludesDeletedTypes()
    {
        var types = await _repository.GetAllLocalizedAsync<BankAccountTypeResponse>(
            null, "en", TestContext.Current.CancellationToken);

        Assert.Equal([1, 2, 3], types.Select(type => type.Id).Order());
        Assert.Equal("Current account", Assert.Single(types, type => type.Id == 1).Name);
    }

    [Theory]
    [InlineData("en", "Current account")]
    [InlineData("fr", "Compte courant")]
    [InlineData("ar", null)]
    public async Task GetByIdOrDefaultLocalizedAsync_ReturnsRequestedTranslation(string languageId, string? expectedName)
    {
        var type = await _repository.GetByIdOrDefaultLocalizedAsync<BankAccountTypeResponse>(
            1, languageId, TestContext.Current.CancellationToken);

        Assert.NotNull(type);
        Assert.Equal(1, type.Id);
        Assert.Equal(expectedName, type.Name);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(999)]
    public async Task GetByIdOrDefaultLocalizedAsync_WhenTypeIsNotActive_ReturnsNull(int id)
    {
        Assert.Null(await _repository.GetByIdOrDefaultLocalizedAsync<BankAccountTypeResponse>(
            id, "en", TestContext.Current.CancellationToken));
    }
}
