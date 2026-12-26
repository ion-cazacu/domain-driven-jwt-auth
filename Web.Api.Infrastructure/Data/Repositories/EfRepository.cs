using Microsoft.EntityFrameworkCore;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Interfaces.Gateway.Repositories;

namespace Web.Api.Infrastructure.Data.Repositories;

/// <summary>
/// Base EF Core repository that stages changes on <see cref="AppDbContext"/> without committing implicitly.
/// </summary>
/// <typeparam name="T">Domain entity type.</typeparam>
/// <typeparam name="TId">Entity identifier type.</typeparam>
public abstract class EfRepository<T, TId> : IRepository<T, TId>
    where T : BaseEntity<TId>
    where TId : notnull
{
    /// <summary>Underlying domain database context.</summary>
    protected AppDbContext DbContext { get; }

    /// <summary>Initializes a new repository instance.</summary>
    protected EfRepository(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }

    /// <inheritdoc />
    public virtual async Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<T>().FindAsync([id], cancellationToken);
    }

    /// <inheritdoc />
    public virtual async Task<List<T>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public virtual async Task<T?> GetSingleBySpecAsync(
        IQuerySpecification<T> specification,
        CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public virtual async Task<List<T>> ListBySpecAsync(
        IQuerySpecification<T> specification,
        CancellationToken cancellationToken = default)
    {
        return await ApplySpecification(specification).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public virtual void Add(T entity) => DbContext.Set<T>().Add(entity);

    /// <inheritdoc />
    public virtual void Update(T entity) => DbContext.Set<T>().Update(entity);

    /// <inheritdoc />
    public virtual void Delete(T entity) => DbContext.Set<T>().Remove(entity);

    private IQueryable<T> ApplySpecification(IQuerySpecification<T> specification)
    {
        IQueryable<T> query = DbContext.Set<T>();

        if (specification.AsNoTracking)
        {
            query = query.AsNoTracking();
        }

        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));
        query = specification.IncludeStrings.Aggregate(query, (current, include) => current.Include(include));

        return query.Where(specification.Criteria);
    }
}
