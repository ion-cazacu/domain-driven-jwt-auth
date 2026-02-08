using System.Security.Claims;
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
        var userResult = await _identityManager.CreateUserAsync(message.Email, message.Password, message.Roles);
        if (userResult.IsFailure)
        {
            outputPort.Handle(new EmployeeCreateResponse(new[] { userResult.Error }));
            return false;
        }

        var userId = userResult.Value.ToString();

        var employee = new Employee(userResult.Value, message.FirstName, message.LastName);

        try
        {
            await _employeeRepository.Add(employee);

            var claims = new List<Claim>
            {
                new(Constants.IdentityConstants.Claims.EmployeeId, employee.Id.ToString()),
                new(Constants.IdentityConstants.Claims.UserId, userId)
            };

            var claimsResult = await _identityManager.AddUserClaimsAsync(userId, claims);
            if (claimsResult.IsFailure)
            {
                outputPort.Handle(new EmployeeCreateResponse(new[] { claimsResult.Error }));
                return false;
            }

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
