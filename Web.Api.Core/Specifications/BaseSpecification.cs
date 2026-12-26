using System.Linq.Expressions;
using Web.Api.Core.Interfaces.Gateway.Repositories;

namespace Web.Api.Core.Specifications;

/// <summary>
/// Base implementation of <see cref="IQuerySpecification{T}"/> with fluent include and tracking helpers.
/// </summary>
/// <typeparam name="T">Entity type targeted by the specification.</typeparam>
public abstract class BaseSpecification<T> : IQuerySpecification<T>
{
    private readonly List<Expression<Func<T, object>>> _includes = [];
    private readonly List<string> _includeStrings = [];

    /// <inheritdoc />
    public Expression<Func<T, bool>> Criteria { get; }

    /// <inheritdoc />
    public IReadOnlyList<Expression<Func<T, object>>> Includes => _includes.AsReadOnly();

    /// <inheritdoc />
    public IReadOnlyList<string> IncludeStrings => _includeStrings.AsReadOnly();

    /// <inheritdoc />
    public bool AsNoTracking { get; private set; }

    /// <summary>Initializes a new specification with a filter predicate.</summary>
    protected BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        Criteria = criteria;
    }

    /// <summary>Adds a strongly-typed include expression.</summary>
    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        ArgumentNullException.ThrowIfNull(includeExpression);
        _includes.Add(includeExpression);
    }

    /// <summary>Adds a string-based include path.</summary>
    protected void AddInclude(string includeString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(includeString);
        _includeStrings.Add(includeString);
    }

    /// <summary>Disables EF Core change tracking for read-only queries.</summary>
    protected void EnableNoTracking() => AsNoTracking = true;
}
