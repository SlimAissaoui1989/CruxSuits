using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Repositories;

public sealed class CountryRepositoryTests
{
    [Fact]
    public async Task Code_assignment_queries_exclude_the_current_country()
    {
        using var fixture = new CountryRepositoryFixture();
        var existing = CountryRepositoryFixture.CreateCountry();
        fixture.Context.Countries.Add(existing);
        await fixture.Context.SaveChangesAsync(TestContext.Current.CancellationToken);

        Assert.False(await fixture.Repository.IsAlpha3CodeAssignedToAnotherCountryAsync(
            existing.Id, existing.Alpha3Code, TestContext.Current.CancellationToken));
        Assert.False(await fixture.Repository.IsNumericCodeAssignedToAnotherCountryAsync(
            existing.Id, existing.NumericCode, TestContext.Current.CancellationToken));
        Assert.True(await fixture.Repository.IsAlpha3CodeAssignedToAnotherCountryAsync(
            "OTHER", existing.Alpha3Code, TestContext.Current.CancellationToken));
        Assert.True(await fixture.Repository.IsNumericCodeAssignedToAnotherCountryAsync(
            "OTHER", existing.NumericCode, TestContext.Current.CancellationToken));
    }

    #region AddAsync

    // Success case: verifies AddAsync adds and tracks country;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task AddAsync_AddsAndTracksCountry()
    {
        using var fixture = new CountryRepositoryFixture();
        var country = CountryRepositoryFixture.CreateCountry();

        var result = await fixture.Repository.AddAsync(country, TestContext.Current.CancellationToken);

        Assert.Same(country, result);
        Assert.Equal(EntityState.Added, fixture.Context.Entry(country).State);
    }

    #endregion

    #region UpdateAsync

    // Success case: verifies UpdateAsync updates and tracks country;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task UpdateAsync_UpdatesAndTracksCountry()
    {
        using var fixture = new CountryRepositoryFixture();
        var existing = CountryRepositoryFixture.CreateCountry();
        fixture.Context.Countries.Add(existing);
        await fixture.Context.SaveChangesAsync(TestContext.Current.CancellationToken);
        var update = CountryRepositoryFixture.CreateCountry(alpha3Code: "USA", numericCode: "841");

        var result = await fixture.Repository.UpdateAsync(update, TestContext.Current.CancellationToken);

        Assert.Same(existing, result);
        Assert.Equal("USA", existing.Alpha3Code);
        Assert.Equal("841", existing.NumericCode);
        Assert.Equal(EntityState.Modified, fixture.Context.Entry(existing).State);
    }

    #endregion
}
