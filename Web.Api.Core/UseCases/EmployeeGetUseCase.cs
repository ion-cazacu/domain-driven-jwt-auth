using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Domain;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

public sealed class EmployeeGetUseCase : IEmployeeGetUseCase
{
    private readonly IIdentityManager _identityManager;
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeGetUseCase(IIdentityManager identityManager, IEmployeeRepository employeeRepository)
    {
        _identityManager = identityManager;
        _employeeRepository = employeeRepository;
    }

    public async Task<bool> Handle(EmployeeGetRequest message, IOutputPort<EmployeeGetResponse> outputPort)
    {
        if (!Guid.TryParse(message.EmployeeId, out Guid employeeId))
        {
            // generic error message
            // log the exception details internally
            outputPort.Handle(new EmployeeGetResponse(new[] { new Error("get_employee_failed", "") }));
            return false;
        }

        try
        {
            var employee = await _employeeRepository.FindByIdAsync(employeeId);
            if (employee == null)
            {
                // generic error message
                // log the exception details internally
                outputPort.Handle(new EmployeeGetResponse(new[] { new Error("get_employee_failed", "") }));
                return false;
            }

            var identityResult = await _identityManager.GetUserByIdAsync(employee.UserId.ToString());
            if (identityResult.IsFailure)
            {
                // generic error message
                // log the exception details internally
                outputPort.Handle(new EmployeeGetResponse(new[] { identityResult.Error }));
                return false;
            }

            var employeeDto = new EmployeeDto(employee.Id,
                employee.FirstName,
                employee.LastName,
                identityResult.Value.Email,
                identityResult.Value.UserName
            );

            outputPort.Handle(new EmployeeGetResponse(employeeDto, true));
            return true;
        }
        catch (Exception ex)
        {
            // generic error message
            // log the exception details internally
            outputPort.Handle(new EmployeeGetResponse(new[] { new Error("get_employee_failed", ex.Message) }));
            return false;
        }
    }
}
