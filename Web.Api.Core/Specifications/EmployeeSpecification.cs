using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;

namespace Web.Api.Core.Specifications;

/// <summary>
/// Specification locating an <see cref="Employee"/> by its strongly-typed identifier or linked user identifier.
/// </summary>
public sealed class EmployeeSpecification : BaseSpecification<Employee>
{
    /// <summary>Matches an employee by <see cref="EmployeeId"/>.</summary>
    public EmployeeSpecification(EmployeeId employeeId, bool asNoTracking = true)
        : base(x => x.Id == employeeId)
    {
        if (asNoTracking)
        {
            EnableNoTracking();
        }
    }

    /// <summary>Matches an employee by its linked identity <paramref name="userId"/>.</summary>
    public EmployeeSpecification(Guid userId, bool asNoTracking = true)
        : base(x => x.UserId == userId)
    {
        if (asNoTracking)
        {
            EnableNoTracking();
        }
    }
}
