using System.ComponentModel.DataAnnotations;

namespace BeerCatalog.Api.Validation;

// A value that is sent must not be empty or only spaces. A missing value passes.
public class NotBlankAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is null || (value is string text && !string.IsNullOrWhiteSpace(text));
    }
}
