using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Core.Domain.Events;

/// <summary>
/// Raised when a new <see cref="Entities.Employee"/> aggregate is created.
/// </summary>
/// <param name="EmployeeId">Identifier of the newly created employee.</param>
/// <param name="UserId">Identifier of the linked identity user.</param>
/// <param name="OccurredAtUtc">UTC timestamp when the event was created.</param>
public sealed record EmployeeCreatedDomainEvent(
    EmployeeId EmployeeId,
    Guid UserId,
    DateTimeOffset OccurredAtUtc) : IDomainEvent;
