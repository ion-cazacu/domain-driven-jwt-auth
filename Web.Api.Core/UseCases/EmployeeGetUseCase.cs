using Microsoft.Extensions.Logging;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Domain;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

/// <summary>
/// Loads an employee aggregate joined with its identity user contact details.
/// </summary>
public sealed class EmployeeGetUseCase : IEmployeeGetUseCase
{
    private readonly IIdentityManager _identityManager;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILogger<EmployeeGetUseCase> _logger;

    /// <summary>Initializes a new instance of <see cref="EmployeeGetUseCase"/>.</summary>
    public EmployeeGetUseCase(
        IIdentityManager identityManager,
        IEmployeeRepository employeeRepository,
        ILogger<EmployeeGetUseCase> logger)
    {
        _identityManager = identityManager;
        _employeeRepository = employeeRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<EmployeeDto>> ExecuteAsync(
        EmployeeGetRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.EmployeeId.IsEmpty)
        {
            return Error.Validation("employee.invalid_id", "A valid non-empty employee identifier is required.");
        }

        try
        {
            var employee = await _employeeRepository.FindByIdAsync(request.EmployeeId, cancellationToken);
            if (employee is null)
            {
                return Error.NotFound("employee.not_found", "Employee was not found.");
            }

            var identityResult = await _identityManager.GetUserByIdAsync(employee.UserId, cancellationToken);
            if (identityResult.IsFailure)
            {
                return identityResult.Error;
            }

            return new EmployeeDto(
                employee.Id,
                employee.Name.FirstName,
                employee.Name.LastName,
                identityResult.Value.Email,
                identityResult.Value.UserName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected failure while loading employee {EmployeeId}.", request.EmployeeId);
            return Error.Unexpected("employee.get_failed", "Unable to retrieve employee record.");
        }
    }
}
