namespace Web.Api.Core.Domain.Entities;

/// <summary>
/// Base class for domain entities with a strongly-typed identifier and UTC audit timestamps.
/// </summary>
/// <typeparam name="TId">Type of the entity identifier.</typeparam>
public abstract class BaseEntity<TId> where TId : notnull
{
    /// <summary>Gets or sets the entity identifier.</summary>
    public TId Id { get; protected init; } = default!;

    /// <summary>Gets or sets the UTC timestamp when the entity was created.</summary>
    public DateTimeOffset CreatedAtUtc { get; set; }

    /// <summary>Gets or sets the UTC timestamp when the entity was last modified.</summary>
    public DateTimeOffset ModifiedAtUtc { get; set; }
}
