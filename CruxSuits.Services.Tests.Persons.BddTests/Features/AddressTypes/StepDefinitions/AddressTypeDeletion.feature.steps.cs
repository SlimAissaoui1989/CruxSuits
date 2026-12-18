using System.Net;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.Address;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypes.StepDefinitions;

public sealed partial class AddressTypeSteps
{
    private Guid _addressOwnerId;
    private int _addressId;

    [Given("an address exists with the requested address type")]
    public async Task GivenAddressUsesType()
    {
        _addressTypeId = await SeedAddressTypeAsync(true, false, "Home");

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var owner = new NaturalPerson
        {
            Id = Guid.NewGuid(),
            FirstName = "Alice",
            LastName = "Martin",
            DisplayName = "Alice Martin",
            CreatedDate = DateTime.UtcNow
        };
        var address = new Address
        {
            PersonBase = owner,
            AddressString = "12 Main Street",
            PostalCode = "1000",
            LocalityId = "TN-TU-BRD",
            AddressTypeId = _addressTypeId
        };
        context.Add(address);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        _addressOwnerId = owner.Id;
        _addressId = address.Id;
    }

    [When("the client deletes the address type")]
    public async Task WhenClientDeletesAddressType() =>
        _response = await Client.DeleteAsync(AddressTypeUrl(_addressTypeId), TestAuthenticationMode.User);

    [Then("the address type is no longer available for reading")]
    public async Task ThenTypeIsNoLongerReadable()
    {
        using var response = await Client.GetAsync(AddressTypeUrl(_addressTypeId), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then("the existing address is still readable")]
    public async Task ThenExistingAddressIsReadable()
    {
        var address = await Client.GetAsJsonAsync<AddressResponse>(
            $"/api/v1/Persons/{_addressOwnerId}/Addresses/{_addressId}", TestAuthenticationMode.User);
        Assert.NotNull(address);
        Assert.Equal(_addressId, address.Id);
        Assert.Equal(_addressTypeId, address.AddressTypeId);
    }

    [Then("the address type is no longer available for new addresses")]
    public async Task ThenDeletedTypeCannotBeUsedForNewAddress()
    {
        using var response = await Client.PostAsync($"/api/v1/Persons/{_addressOwnerId}/Addresses",
            new AddressRequest
            {
                AddressString = "24 Main Street",
                PostalCode = "1000",
                LocalityId = "TN-TU-BRD",
                AddressTypeId = _addressTypeId
            }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
