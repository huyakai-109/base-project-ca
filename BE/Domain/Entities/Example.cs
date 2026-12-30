using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Constants;
using Domain.IEntities;

namespace Domain.Entities;

// The template entity: copy its shape (audit fields, soft delete, optimistic
// concurrency) for a new aggregate, then delete it.
[Table("Examples")]
public class Example : BaseEntity, IIsDeletedEntity
{
    [MaxLength(FieldLimits.Example.Name)]
    public required string Name { get; set; }

    [MaxLength(FieldLimits.Example.Description)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    // Object key in the private bucket, never a public URL.
    [MaxLength(FieldLimits.ObjectKey)]
    public string? AttachmentObjectKey { get; set; }

    [MaxLength(FieldLimits.FileName)]
    public string? AttachmentFileName { get; set; }

    // Changed on every write; a stale value from the client fails the save.
    [ConcurrencyCheck]
    public Guid Version { get; set; } = Guid.NewGuid();

    public bool IsDeleted { get; set; }
}
