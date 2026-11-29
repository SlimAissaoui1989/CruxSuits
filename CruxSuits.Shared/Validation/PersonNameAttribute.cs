using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.Validation;

public sealed class PersonNameAttribute : RegularExpressionAttribute
{
    public PersonNameAttribute()
        : base(@"[\p{L}\p{M}]+(?:[ '\u2019-][\p{L}\p{M}]+)*")
    {
        ErrorMessage = "The name must contain letters separated only by spaces, apostrophes, or hyphens.";
    }
}
