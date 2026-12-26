using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

/// <summary>
/// Repository contract for the <see cref="Employee"/> aggregate root.
/// </summary>
public interface IEmployeeRepository : IRepository<Employee, EmployeeId>
{
    /// <summary>Finds an employee by its strongly-typed identifier.</summary>
    Task<Employee?> FindByIdAsync(EmployeeId id, CancellationToken cancellationToken = default);

    /// <summary>Finds an employee linked to the specified identity user identifier.</summary>
    Task<Employee?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
