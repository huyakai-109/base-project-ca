using Application.Dtos.Base;
using Domain.Entities;
using Domain.Helpers;

namespace Application.Features.Examples;

// Filtering and projection shared by the list, export and detail queries.
internal static class ExampleQueries
{
    // Allow-list of sortable columns: a sort column from a request never reaches the query unchecked.
    public static readonly string[] SortableColumns =
        [nameof(Example.Name), nameof(Example.IsActive), nameof(Example.CreatedAt), nameof(Example.UpdatedAt)];

    public static bool IsSortable(string? column) =>
        string.IsNullOrWhiteSpace(column) || SortableColumns.Contains(column, StringComparer.OrdinalIgnoreCase);

    public static IQueryable<Example> Filter(this IQueryable<Example> query, ExamplesSearchDto search)
    {
        if (!string.IsNullOrWhiteSpace(search.Keyword))
        {
            var keyword = search.Keyword.Trim();
            query = query.Where(e => e.Name.Contains(keyword) || (e.Description != null && e.Description.Contains(keyword)));
        }

        if (search.IsActive.HasValue)
        {
            query = query.Where(e => e.IsActive == search.IsActive.Value);
        }

        return string.IsNullOrWhiteSpace(search.Column)
            ? query.OrderByDescending(e => e.CreatedAt)
            : query.ApplySorting(search.Column, search.Ascending);
    }

    public static IQueryable<ExampleDto> Project(this IQueryable<Example> query) =>
        query.Select(e => new ExampleDto
        {
            Id = e.Id,
            Name = e.Name,
            Description = e.Description,
            IsActive = e.IsActive,
            AttachmentFileName = e.AttachmentFileName,
            Version = e.Version,
            CreatedAt = e.CreatedAt,
            UpdatedAt = e.UpdatedAt,
        });

    public static ExampleDto ToDto(this Example e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        IsActive = e.IsActive,
        AttachmentFileName = e.AttachmentFileName,
        Version = e.Version,
        CreatedAt = e.CreatedAt,
        UpdatedAt = e.UpdatedAt,
    };
}

public class ExamplesSearchDto : SearchDto
{
    public bool? IsActive { get; set; }
}
