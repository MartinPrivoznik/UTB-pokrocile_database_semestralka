using System.ComponentModel.DataAnnotations;

namespace BeerCatalog.Api.Validation;

// The text must be a GUID. A missing value passes; [Required] takes care of that.
public class GuidTextAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is null || (value is string text && Guid.TryParse(text, out _));
    }
}
