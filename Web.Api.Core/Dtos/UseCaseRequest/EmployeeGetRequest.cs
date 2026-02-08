using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;

namespace Web.Api.Core.Dtos.UseCaseRequest;

public class EmployeeGetRequest : IUseCaseRequest<EmployeeGetResponse>
{
    public string? EmployeeId { get; }
    
    public EmployeeGetRequest(string? employeeId)
    {
        EmployeeId = employeeId;
    }
}
