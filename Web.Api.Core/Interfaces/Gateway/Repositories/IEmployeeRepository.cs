using Web.Api.Core.Domain.Entities;

namespace Web.Api.Core.Interfaces.Gateway.Repositories;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> FindByIdAsync(Guid id);
}
