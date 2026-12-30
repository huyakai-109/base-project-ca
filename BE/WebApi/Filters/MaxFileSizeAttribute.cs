using System.ComponentModel.DataAnnotations;

namespace WebApi.Filters;

// Validates one IFormFile or a list of them against a size limit in megabytes.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class MaxFileSizeAttribute(int maxSizeMb) : ValidationAttribute
{
    private readonly long _maxBytes = maxSizeMb * 1024L * 1024L;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        List<IFormFile> files = value switch
        {
            IFormFile file => [file],
            IEnumerable<IFormFile> list => list.ToList(),
            _ => [],
        };

        var tooLarge = files.Where(f => f.Length > _maxBytes).Select(f => f.FileName).ToList();
        return tooLarge.Count == 0
            ? ValidationResult.Success
            : new ValidationResult($"File size exceeds the limit ({maxSizeMb} MB): {string.Join(", ", tooLarge)}");
    }
}
