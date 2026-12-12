using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Tests.Shared.EntityFramework;

public class DbContextApiFixture<TContext>(TestApiFactory<TContext> factory) : TestApiFixture<TContext>(factory)
    where TContext : DbContext
{
    private bool _createdDatabase;

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<TContext>();
        _createdDatabase = await context.Database.EnsureCreatedAsync(cancellationToken);
    }

    public override async Task DisposeAsync()
    {
        try
        {
            if (_createdDatabase)
            {
                await using var scope = Factory.Services.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<TContext>();
                await context.Database.EnsureDeletedAsync();
                _createdDatabase = false;
            }
        }
        finally
        {
            await base.DisposeAsync();
        }
    }
}
