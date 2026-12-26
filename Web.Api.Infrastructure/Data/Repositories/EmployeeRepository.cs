using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Specifications;

namespace Web.Api.Infrastructure.Data.Repositories;

/// <summary>
/// EF Core repository implementation for <see cref="Employee"/> aggregates.
/// </summary>
public sealed class EmployeeRepository : EfRepository<Employee, EmployeeId>, IEmployeeRepository
{
    /// <summary>Initializes a new instance of <see cref="EmployeeRepository"/>.</summary>
    public EmployeeRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    /// <inheritdoc />
    public Task<Employee?> FindByIdAsync(EmployeeId id, CancellationToken cancellationToken = default)
    {
        return GetSingleBySpecAsync(new EmployeeSpecification(id), cancellationToken);
    }

    /// <inheritdoc />
    public Task<Employee?> FindByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return GetSingleBySpecAsync(new EmployeeSpecification(userId), cancellationToken);
    }
}
