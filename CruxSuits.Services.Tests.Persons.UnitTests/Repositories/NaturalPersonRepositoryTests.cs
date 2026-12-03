using AutoMapper;
using CruxIT.Library.DataToolkit.RepositoryPattern;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Repositories;

public sealed class NaturalPersonRepositoryTests
{
    #region AddAsync

    // Contract check: verifies AddAsync trims name fields and constructs the full name.
    // A pass confirms the normalized names are persisted on creation.
    // Failure signals a regression in person name preparation.
    [Fact]
    public async Task AddAsync_TrimsNamesAndPersistsFullName()
    {
        await using var context = CreateContext();
        var repository = CreateRepository(context);
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPerson { FirstName = "  Anne-Marie ", LastName = " O'Neil  " };

        var addedPerson = await repository.AddAsync(person, cancellation.Token);
        await context.SaveChangesAsync(cancellation.Token);
        context.ChangeTracker.Clear();

        var savedPerson = await context.NaturalPersons.SingleAsync(
            existing => existing.Id == addedPerson.Id, cancellation.Token);
        Assert.Equal("Anne-Marie", savedPerson.FirstName);
        Assert.Equal("O'Neil", savedPerson.LastName);
        Assert.Equal("Anne-Marie O'Neil", savedPerson.DisplayName);
    }

    #endregion

    #region UpdateAsync

    // Contract check: verifies UpdateAsync replaces the stored full name when names change.
    // A pass confirms the normalized names and recomputed full name are persisted.
    // Failure signals that the repository left a stale name.
    [Fact]
    public async Task UpdateAsync_TrimsNamesAndReplacesFullName()
    {
        await using var context = CreateContext();
        var repository = CreateRepository(context);
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPerson
        {
            Id = Guid.NewGuid(),
            FirstName = "Alice",
            LastName = "Martin",
            DisplayName = "Alice Martin"
        };
        context.NaturalPersons.Add(person);
        await context.SaveChangesAsync(cancellation.Token);
        person.FirstName = " Élodie ";
        person.LastName = " De Martin ";

        await repository.UpdateAsync(person, cancellation.Token);
        await context.SaveChangesAsync(cancellation.Token);
        context.ChangeTracker.Clear();

        var savedPerson = await context.NaturalPersons.SingleAsync(existing => existing.Id == person.Id, cancellation.Token);
        Assert.Equal("Élodie", savedPerson.FirstName);
        Assert.Equal("De Martin", savedPerson.LastName);
        Assert.Equal("Élodie De Martin", savedPerson.DisplayName);
    }

    #endregion

    private static PersonContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<PersonContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        return new PersonContext(options);
    }

    private static NaturalPersonRepository CreateRepository(PersonContext context)
    {
        var unitOfWork = new Mock<IPersonUnitOfWork>();
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.Trace).Returns(Mock.Of<ITraceRepository>());
        unitOfWork.SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.Setup(work => work.Set<NaturalPerson>()).Returns(context.NaturalPersons);
        return new NaturalPersonRepository(unitOfWork.Object, Mock.Of<IMapper>());
    }
}
