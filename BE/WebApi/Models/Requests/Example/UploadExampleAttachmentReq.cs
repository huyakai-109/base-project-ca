using System.ComponentModel.DataAnnotations;
using WebApi.Filters;

namespace WebApi.Models.Requests.Example;

public class UploadExampleAttachmentReq
{
    [Required]
    [MaxFileSize(10)]
    [AllowedExtensions(".pdf", ".png", ".jpg", ".jpeg", ".xlsx", ".docx")]
    public required IFormFile File { get; set; }
}
