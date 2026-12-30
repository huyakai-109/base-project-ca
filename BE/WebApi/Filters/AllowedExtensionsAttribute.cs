using System.ComponentModel.DataAnnotations;

namespace WebApi.Filters;

// Checks the file name extension of one IFormFile or a list of them. A first
// filter only: content that matters (images) is also sniffed in the service.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class AllowedExtensionsAttribute(params string[] extensions) : ValidationAttribute
{
    private readonly HashSet<string> _extensions = new(extensions, StringComparer.OrdinalIgnoreCase);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        List<IFormFile> files = value switch
        {
            IFormFile file => [file],
            IEnumerable<IFormFile> list => list.ToList(),
            _ => [],
        };

        var refused = files.Where(f => !_extensions.Contains(Path.GetExtension(f.FileName))).Select(f => f.FileName).ToList();
        return refused.Count == 0
            ? ValidationResult.Success
            : new ValidationResult($"File type not allowed (allowed: {string.Join(", ", _extensions)}): {string.Join(", ", refused)}");
    }
}
