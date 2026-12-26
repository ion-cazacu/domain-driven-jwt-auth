namespace Web.Api.Core.Domain.Events;

/// <summary>
/// Marker interface for domain events raised by aggregate roots.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// UTC timestamp indicating when the event occurred.
    /// </summary>
    DateTimeOffset OccurredAtUtc { get; }
}
