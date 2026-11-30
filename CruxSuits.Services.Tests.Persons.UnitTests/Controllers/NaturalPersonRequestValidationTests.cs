using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class NaturalPersonRequestValidationTests
{
    // Contract check: verifies both name fields use the same rule on create and update.
    // A pass confirms valid name separators and Unicode letters are accepted.
    // Failure signals that a valid name was rejected or an invalid name was accepted.
    [Theory]
    [InlineData("Élodie", true)]
    [InlineData("أمينة", true)]
    [InlineData("Alice Jo", true)]
    [InlineData("O'Neil", true)]
    [InlineData("O’Neil", true)]
    [InlineData("Anne-Marie", true)]
    [InlineData("Al1ce", false)]
    [InlineData("Ali.ce", false)]
    [InlineData("Alice\tJo", false)]
    [InlineData("-Alice", false)]
    [InlineData("", false)]
    [InlineData("   ", false)]
    public void Names_WhenValidated_ApplyTheSameRuleToCreateAndUpdate(string name, bool expected)
    {
        object[] requests =
        [
            new NaturalPersonRequest { FirstName = name, LastName = name },
            new UpdateNaturalPersonRequest { FirstName = name, LastName = name }
        ];

        Assert.All(requests, request =>
        {
            var firstName = new ValidationContext(request) { MemberName = nameof(NaturalPersonRequest.FirstName) };
            var lastName = new ValidationContext(request) { MemberName = nameof(NaturalPersonRequest.LastName) };
            Assert.Equal(expected, Validator.TryValidateProperty(name, firstName, null));
            Assert.Equal(expected, Validator.TryValidateProperty(name, lastName, null));
        });
    }
}
