using System.Linq.Expressions;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

/// <summary>
/// Describes a reusable query filter, eager-loading includes, and tracking behavior for repositories.
/// </summary>
/// <typeparam name="T">Entity type being queried.</typeparam>
public interface IQuerySpecification<T>
{
    /// <summary>Filter predicate applied to the query.</summary>
    Expression<Func<T, bool>> Criteria { get; }

    /// <summary>Strongly-typed navigation property include expressions.</summary>
    IReadOnlyList<Expression<Func<T, object>>> Includes { get; }

    /// <summary>String-based navigation property include paths.</summary>
    IReadOnlyList<string> IncludeStrings { get; }

    /// <summary>Gets a value indicating whether change tracking should be disabled for this query.</summary>
    bool AsNoTracking { get; }
}
