using CruxSuits.Shared.DTOs.Persons.Person;
using System.ComponentModel.DataAnnotations;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class PersonRequestValidationTests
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
            new PersonRequest { FirstName = name, LastName = name },
            new UpdatePersonRequest { FirstName = name, LastName = name }
        ];

        Assert.All(requests, request =>
        {
            var firstName = new ValidationContext(request) { MemberName = nameof(PersonRequest.FirstName) };
            var lastName = new ValidationContext(request) { MemberName = nameof(PersonRequest.LastName) };
            Assert.Equal(expected, Validator.TryValidateProperty(name, firstName, null));
            Assert.Equal(expected, Validator.TryValidateProperty(name, lastName, null));
        });
    }
}
