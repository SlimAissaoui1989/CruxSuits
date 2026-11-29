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

public sealed class PersonBaseRepositoryTests
{
    #region AddAsync

    // Contract check: verifies AddAsync generates and persists an ID even if the caller supplied one.
    // A pass confirms the repository assigns a new, non-empty ID.
    // Failure signals a regression in ID generation.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AddAsync_GeneratesAndPersistsNewId(bool hasSuppliedId)
    {
        var options = new DbContextOptionsBuilder<PersonContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        await using var context = new PersonContext(options);
        var unitOfWork = new Mock<IPersonUnitOfWork>();
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.As<IUnitOfWork>().SetupGet(work => work.Trace).Returns(Mock.Of<ITraceRepository>());
        unitOfWork.SetupGet(work => work.DbContext).Returns(context);
        unitOfWork.Setup(work => work.Set<Person>()).Returns(context.Persons);
        var repository = new PersonBaseRepository<Person>(unitOfWork.Object);
        using var cancellation = new CancellationTokenSource();
        var suppliedId = hasSuppliedId ? Guid.NewGuid() : Guid.Empty;
        var person = new Person { Id = suppliedId, FirstName = "Alice", LastName = "Martin", FullName = "Alice Martin" };

        var added = await repository.AddAsync(person, cancellation.Token);

        Assert.NotEqual(Guid.Empty, added.Id);
        Assert.NotEqual(suppliedId, added.Id);
        Assert.Equal(added.Id, person.Id);

        await context.SaveChangesAsync(cancellation.Token);
        context.ChangeTracker.Clear();
        var saved = await context.Persons.SingleAsync(existing => existing.Id == added.Id, cancellation.Token);
        Assert.Equal(added.Id, saved.Id);
    }

    #endregion
}
