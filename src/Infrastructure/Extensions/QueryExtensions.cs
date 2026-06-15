using System.Linq;
using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Infrastructure.Extensions;

/// <summary>
/// Extension methods for entity queries with soft delete support
/// </summary>
public static class QueryExtensions
{
    /// <summary>
    /// Filters out soft-deleted entities
    /// </summary>
    public static IQueryable<T> WhereNotDeleted<T>(this IQueryable<T> query) 
        where T : BaseEntity
    {
        return query.Where(e => !e.IsDeleted);
    }

    /// <summary>
    /// Gets only soft-deleted entities
    /// </summary>
    public static IQueryable<T> WhereDeleted<T>(this IQueryable<T> query) 
        where T : BaseEntity
    {
        return query.Where(e => e.IsDeleted);
    }
}
