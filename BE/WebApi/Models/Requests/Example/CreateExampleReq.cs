using System.ComponentModel.DataAnnotations;
using Domain.Constants;

namespace WebApi.Models.Requests.Example;

public class CreateExampleReq
{
    [Required]
    [MaxLength(FieldLimits.Example.Name)]
    public required string Name { get; set; }

    [MaxLength(FieldLimits.Example.Description)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
