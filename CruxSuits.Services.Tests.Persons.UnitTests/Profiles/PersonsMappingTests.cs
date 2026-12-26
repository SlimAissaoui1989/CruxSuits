using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Persons.Profiles;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Profiles;

public sealed class PersonsMappingTests
{
    [Fact]
    public void AddressUpdate_PreservesIdentityAndOwner()
    {
        var mapper = new MapperConfiguration(config => config.AddProfile<AddressProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var ownerId = Guid.NewGuid();
        var owner = new NaturalPerson { Id = ownerId };
        var address = new Address { Id = 12, PersonBaseId = ownerId, PersonBase = owner, Note = "Old note" };
        var request = new UpdateAddressRequest
        {
            AddressString = "24 Main Street",
            PostalCode = "1000",
            LocalityId = "TN-TU-BRD",
            AddressTypeId = 4
        };

        mapper.Map(request, address);

        Assert.Equal(12, address.Id);
        Assert.Equal(ownerId, address.PersonBaseId);
        Assert.Same(owner, address.PersonBase);
        Assert.Equal(request.AddressString, address.AddressString);
        Assert.Equal(request.PostalCode, address.PostalCode);
        Assert.Equal(request.LocalityId, address.LocalityId);
        Assert.Equal(request.AddressTypeId, address.AddressTypeId);
        Assert.Null(address.Note);
    }

    [Fact]
    public void AddressTypeNameUpdate_PreservesCompositeIdentity()
    {
        var mapper = new MapperConfiguration(config => config.AddProfile<AddressTypeNameProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var addressType = new AddressType { Id = 4 };
        var name = new AddressTypeName { Id = 12, AddressTypeId = 4, LanguageId = "fr", Name = "Domicile", AddressType = addressType };

        mapper.Map(new UpdateAddressTypeNameRequest { Name = "Adresse" }, name);

        Assert.Equal(12, name.Id);
        Assert.Equal(4, name.AddressTypeId);
        Assert.Equal("fr", name.LanguageId);
        Assert.Same(addressType, name.AddressType);
        Assert.Equal("Adresse", name.Name);
    }

    [Fact]
    public void NaturalPersonUpdate_PreservesIdentityAndClearsOmittedOptionalFields()
    {
        var mapper = new MapperConfiguration(config => config.AddProfile<NaturalPersonProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var id = Guid.NewGuid();
        var person = new NaturalPerson { Id = id, NationalityId = "TN", BirthLocalityId = "TN-TU-BRD", BirthDate = new DateOnly(1990, 1, 1) };

        mapper.Map(new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin" }, person);

        Assert.Equal(id, person.Id);
        Assert.Equal("Alice", person.FirstName);
        Assert.Equal("Martin", person.LastName);
        Assert.Null(person.NationalityId);
        Assert.Null(person.BirthLocalityId);
        Assert.Null(person.BirthDate);
    }

    [Fact]
    public void OrganisationUpdate_PreservesIdentityAndClearsAlternateName()
    {
        var mapper = new MapperConfiguration(config => config.AddProfile<OrganisationProfile>(), NullLoggerFactory.Instance).CreateMapper();
        var id = Guid.NewGuid();
        var organisation = new Organisation { Id = id, AlternateName = "Old" };

        mapper.Map(new UpdateOrganisationRequest { DisplayName = "Northwind", OrganisationTypeId = 1 }, organisation);

        Assert.Equal(id, organisation.Id);
        Assert.Equal("Northwind", organisation.DisplayName);
        Assert.Equal(1, organisation.OrganisationTypeId);
        Assert.Null(organisation.AlternateName);
    }
}
