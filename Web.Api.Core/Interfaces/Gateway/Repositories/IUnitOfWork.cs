namespace Web.Api.Core.Interfaces.Gateway.Repositories;

/// <summary>
/// Coordinates atomic persistence of staged domain repository changes.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Persists all pending changes to the underlying data store.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
