using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Dtos.UseCaseResponse;
using Web.Api.Core.Interfaces;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

public sealed class EmployeeCreateUseCase : IEmployeeCreateUseCase
{
    private readonly IIdentityManager _identityManager;
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeCreateUseCase(IIdentityManager identityManager, IEmployeeRepository employeeRepository)
    {
        _identityManager = identityManager;
        _employeeRepository = employeeRepository;
    }

    // todo: refactor to use transaction scope
    public async Task<bool> Handle(EmployeeCreateRequest message, IOutputPort<EmployeeCreateResponse> outputPort)
    {
        try
        {
            var createResult = await _identityManager.CreateUserAsync(message.Email, message.Password, message.Roles);
            
            if (!createResult.Success)
            {
                outputPort.Handle(new EmployeeCreateResponse(createResult.Errors));
                return false;
            }

            var employee = new Employee(createResult.UserId, message.FirstName, message.LastName);

            await _employeeRepository.Add(employee);

            outputPort.Handle(new EmployeeCreateResponse(employee.Id, true));
            return true;
        }
        catch (Exception ex)
        {
            outputPort.Handle(new EmployeeCreateResponse(new[] { new Error("create_employee_failed", ex.Message) }));
            return false;
        }
    }
}
