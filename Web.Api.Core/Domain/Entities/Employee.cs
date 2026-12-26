using Web.Api.Core.Domain.Events;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;

namespace Web.Api.Core.Domain.Entities;

/// <summary>
/// Employee aggregate root linked to an external identity user account via <see cref="UserId"/>.
/// </summary>
public sealed class Employee : AggregateRoot<EmployeeId>
{
    /// <summary>Gets the identifier of the associated identity user.</summary>
    public Guid UserId { get; private set; }

    /// <summary>Gets the employee's validated name.</summary>
    public PersonName Name { get; private set; } = null!;

    // Required by EF Core materialization
    private Employee()
    {
    }

    private Employee(EmployeeId id, Guid userId, PersonName name)
    {
        Id = id;
        UserId = userId;
        Name = name;
    }

    /// <summary>
    /// Creates a new <see cref="Employee"/> aggregate enforcing all domain invariants.
    /// </summary>
    /// <param name="userId">Non-empty identity user identifier.</param>
    /// <param name="name">Validated <see cref="PersonName"/> value object.</param>
    /// <param name="occurredAtUtc">UTC timestamp recorded on the creation domain event.</param>
    public static Result<Employee> Create(Guid userId, PersonName name, DateTimeOffset occurredAtUtc)
    {
        if (userId == Guid.Empty)
        {
            return Error.Validation("employee.invalid_user_id", "A valid non-empty user identifier is required.");
        }

        ArgumentNullException.ThrowIfNull(name);

        var employee = new Employee(EmployeeId.New(), userId, name);
        employee.RaiseDomainEvent(new EmployeeCreatedDomainEvent(employee.Id, userId, occurredAtUtc));
        return employee;
    }

    /// <summary>
    /// Updates the employee's name.
    /// </summary>
    /// <param name="name">New validated <see cref="PersonName"/> value object.</param>
    public void UpdateName(PersonName name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }
}
