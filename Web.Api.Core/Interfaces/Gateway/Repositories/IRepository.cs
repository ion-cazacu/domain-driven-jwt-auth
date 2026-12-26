using Web.Api.Core.Domain.Entities;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

/// <summary>
/// Generic persistence contract for domain entities keyed by <typeparamref name="TId"/>.
/// Mutations stage changes on the unit of work and do not implicitly commit.
/// </summary>
/// <typeparam name="T">Domain entity type.</typeparam>
/// <typeparam name="TId">Entity identifier type.</typeparam>
public interface IRepository<T, TId>
    where T : BaseEntity<TId>
    where TId : notnull
{
    /// <summary>Retrieves an entity by its identifier, or <see langword="null"/> if not found.</summary>
    Task<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);

    /// <summary>Returns all entities of type <typeparamref name="T"/>.</summary>
    Task<List<T>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the first entity matching <paramref name="specification"/>, or <see langword="null"/>.</summary>
    Task<T?> GetSingleBySpecAsync(IQuerySpecification<T> specification, CancellationToken cancellationToken = default);

    /// <summary>Returns all entities matching <paramref name="specification"/>.</summary>
    Task<List<T>> ListBySpecAsync(IQuerySpecification<T> specification, CancellationToken cancellationToken = default);

    /// <summary>Stages a new entity for insertion.</summary>
    void Add(T entity);

    /// <summary>Stages an existing entity as modified.</summary>
    void Update(T entity);

    /// <summary>Stages an entity for deletion.</summary>
    void Delete(T entity);
}
