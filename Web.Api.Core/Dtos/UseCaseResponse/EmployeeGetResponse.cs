using Web.Api.Core.Dtos.Domain;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseResponse;

public class EmployeeGetResponse : UseCaseResponseMessage
{
    public EmployeeDto Employee { get; }
    public IEnumerable<Error> Errors { get; }

    public EmployeeGetResponse(IEnumerable<Error> errors, bool success = false, string message = null)
        : base(success, message)
    {
        Errors = errors;
    }

    public EmployeeGetResponse(EmployeeDto employee, bool success = false, string message = null)
        : base(success, message)
    {
        Employee = employee;
    }
}
