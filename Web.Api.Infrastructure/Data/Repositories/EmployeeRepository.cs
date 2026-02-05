using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Specifications;

namespace Web.Api.Infrastructure.Data.Repositories;

public sealed class EmployeeRepository : EfRepository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<Employee?> FindByIdAsync(Guid employeeId)
    {
        return await GetSingleBySpec(new EmployeeSpecification(employeeId));
    }
}
