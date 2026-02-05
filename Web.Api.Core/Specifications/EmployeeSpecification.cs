using Web.Api.Core.Domain.Entities;

namespace Web.Api.Core.Specifications;

public sealed class EmployeeSpecification : BaseSpecification<Employee>
{
    public EmployeeSpecification(Guid employeeId) : base(x => x.Id == employeeId)
    {
    }
}
