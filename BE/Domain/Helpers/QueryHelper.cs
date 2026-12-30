using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Domain.Helpers;

public static class QueryHelper
{
    // Check a sort column from a request with this (or an allow-list) before
    // ApplySorting, and answer a business error instead of throwing.
    public static bool HasProperty<T>(string column) => FindProperty<T>(column) != null;

    public static IQueryable<T> ApplySorting<T>(this IQueryable<T> query, string sortColumn, bool ascending) where T : class
    {
        var propertyInfo = FindProperty<T>(sortColumn)
            ?? throw new InvalidFilterCriteriaException($"The property '{sortColumn}' is not supported for sorting.");

        return ascending
            ? query.OrderBy(entity => EF.Property<object>(entity, propertyInfo.Name))
            : query.OrderByDescending(entity => EF.Property<object>(entity, propertyInfo.Name));
    }

    // In memory: EF.Property only works inside a database query, so read the value by reflection.
    public static IEnumerable<T> ApplySorting<T>(this IEnumerable<T> query, string sortColumn, bool ascending) where T : class
    {
        var propertyInfo = FindProperty<T>(sortColumn)
            ?? throw new InvalidFilterCriteriaException($"The property '{sortColumn}' is not supported for sorting.");

        return ascending
            ? query.OrderBy(propertyInfo.GetValue)
            : query.OrderByDescending(propertyInfo.GetValue);
    }

    private static PropertyInfo? FindProperty<T>(string column) =>
        typeof(T).GetProperties()
            .FirstOrDefault(p => string.Equals(p.Name, column, StringComparison.OrdinalIgnoreCase));
}
