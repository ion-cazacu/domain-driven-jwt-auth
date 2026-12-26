using Web.Api.Core.Domain.Events;

namespace Web.Api.Core.Domain.Entities;

/// <summary>
/// Base class for aggregate roots capable of recording domain events.
/// </summary>
/// <typeparam name="TId">Type of the aggregate root identifier.</typeparam>
public abstract class AggregateRoot<TId> : BaseEntity<TId> where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Gets the domain events raised by this aggregate since it was created or last cleared.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Records a new domain event to be dispatched after persistence.
    /// </summary>
    /// <param name="domainEvent">The domain event to raise.</param>
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Clears all recorded domain events.
    /// </summary>
    public void ClearDomainEvents() => _domainEvents.Clear();
}
