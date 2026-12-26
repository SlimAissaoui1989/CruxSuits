using System.ComponentModel.DataAnnotations;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class PersonsRequestValidationTests
{
    [Fact]
    public void NaturalPersonRequests_ValidateNameAndReferenceLengths()
    {
        object[] invalid =
        [
            new NaturalPersonRequest { FirstName = new string('a', 101), LastName = " ", BirthLocalityId = new string('a', 12), NationalityId = "TUN" },
            new UpdateNaturalPersonRequest { FirstName = "", LastName = new string('a', 101), BirthLocalityId = new string('a', 12), NationalityId = "TUN" }
        ];

        foreach (var request in invalid)
        {
            AssertInvalidMembers(request, nameof(NaturalPersonRequest.FirstName), nameof(NaturalPersonRequest.LastName),
                nameof(NaturalPersonRequest.BirthLocalityId), nameof(NaturalPersonRequest.NationalityId));
        }

        AssertValid(new NaturalPersonRequest { FirstName = "Alice", LastName = "Martin", BirthLocalityId = "TN-TU-BRD", NationalityId = "TN" });
        AssertValid(new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin" });
    }

    [Fact]
    public void AddressRequests_ValidateRequiredFieldsRangesAndLengths()
    {
        AddressRequest[] invalid =
        [
            new AddressRequest { AddressString = " ", PostalCode = "", LocalityId = null!, AddressTypeId = 0, Note = new string('a', 256) },
            new UpdateAddressRequest { AddressString = new string('a', 251), PostalCode = new string('a', 11), LocalityId = new string('a', 12), AddressTypeId = -1, Note = new string('a', 256) }
        ];

        foreach (var request in invalid)
        {
            AssertInvalidMembers(request, nameof(AddressRequest.AddressString), nameof(AddressRequest.PostalCode),
                nameof(AddressRequest.LocalityId), nameof(AddressRequest.AddressTypeId), nameof(AddressRequest.Note));
        }

        AddressRequest[] valid =
        [
            new AddressRequest { AddressString = new string('a', 250), PostalCode = new string('1', 10), LocalityId = new string('a', 11), AddressTypeId = 1, Note = new string('a', 255) },
            new UpdateAddressRequest { AddressString = "12 Main Street", PostalCode = "1000", LocalityId = "TN-TU-BRD", AddressTypeId = 1 }
        ];
        Assert.All(valid, AssertValid);
    }

    [Fact]
    public void OrganisationRequests_ValidateRequiredFieldsRangesAndLengths()
    {
        object[] invalid =
        [
            new OrganisationRequest { DisplayName = " ", AlternateName = new string('a', 101), OrganisationTypeId = 0 },
            new UpdateOrganisationRequest { DisplayName = new string('a', 251), AlternateName = new string('a', 101), OrganisationTypeId = -1 }
        ];

        foreach (var request in invalid)
        {
            AssertInvalidMembers(request, nameof(OrganisationRequest.DisplayName), nameof(OrganisationRequest.AlternateName),
                nameof(OrganisationRequest.OrganisationTypeId));
        }

        AssertValid(new OrganisationRequest { DisplayName = new string('a', 250), AlternateName = new string('a', 100), OrganisationTypeId = 1 });
        AssertValid(new UpdateOrganisationRequest { DisplayName = "Organisation", OrganisationTypeId = 1 });
    }

    [Fact]
    public void AddressTypeNameRequests_ValidateRequiredFieldsAndLengths()
    {
        AssertInvalidMembers(new AddressTypeNameRequest { LanguageId = " ", Name = "" },
            nameof(AddressTypeNameRequest.LanguageId), nameof(AddressTypeNameRequest.Name));
        AssertInvalidMembers(new AddressTypeNameRequest { LanguageId = "eng", Name = new string('a', 251) },
            nameof(AddressTypeNameRequest.LanguageId), nameof(AddressTypeNameRequest.Name));
        AssertInvalidMembers(new UpdateAddressTypeNameRequest { Name = new string('a', 251) },
            nameof(UpdateAddressTypeNameRequest.Name));
        AssertInvalidMembers(new UpdateAddressTypeNameRequest { Name = " " }, nameof(UpdateAddressTypeNameRequest.Name));
        AssertValid(new AddressTypeNameRequest { LanguageId = "fr", Name = new string('a', 250) });
        AssertValid(new UpdateAddressTypeNameRequest { Name = "Domicile" });
    }

    private static void AssertInvalidMembers(object request, params string[] expectedMembers)
    {
        var results = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true));
        Assert.Equal(expectedMembers.Order(), results.SelectMany(result => result.MemberNames).Order());
    }

    private static void AssertValid(object request)
    {
        var results = new List<ValidationResult>();
        Assert.True(Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true));
    }
}
