namespace Web.Api.Core.Exceptions;

public sealed class EntityNotFoundException : Exception
{
    public Guid? EntityId { get; }
    public string EntityType { get; }

    // Default constructor - required for serialization
    public EntityNotFoundException() : base() { }

    // Message constructor - allows custom messages when needed
    public EntityNotFoundException(string message) : base(message) { }

    // Message + inner exception - essential for exception wrapping
    public EntityNotFoundException(string message, Exception innerException) : base(message, innerException) { }

    // Business-specific constructor
    public EntityNotFoundException(string entityType, Guid entityId)
        : base($"Entity {entityType} with Id {entityId} was not found")
    {
        EntityId = entityId;
        EntityType = entityType;
    }

    // Business-specific constructor
    public EntityNotFoundException(string entityType, string criteria)
        : base($"Entity {entityType} with criteria {criteria} was not found")
    {
        EntityId = null;
        EntityType = entityType;
    }
}
