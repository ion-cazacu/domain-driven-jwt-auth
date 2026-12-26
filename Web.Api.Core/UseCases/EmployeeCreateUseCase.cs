using Microsoft.Extensions.Logging;
using Web.Api.Core.Constants;
using Web.Api.Core.Domain.Entities;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.Gateway.Repositories;
using Web.Api.Core.Interfaces.Services;
using Web.Api.Core.Interfaces.UseCases;

namespace Web.Api.Core.UseCases;

/// <summary>
/// Creates an identity user and a linked <see cref="Employee"/> aggregate with compensating rollback on failure.
/// </summary>
public sealed class EmployeeCreateUseCase : IEmployeeCreateUseCase
{
    private readonly IIdentityManager _identityManager;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<EmployeeCreateUseCase> _logger;

    /// <summary>Initializes a new instance of <see cref="EmployeeCreateUseCase"/>.</summary>
    public EmployeeCreateUseCase(
        IIdentityManager identityManager,
        IEmployeeRepository employeeRepository,
        IUnitOfWork unitOfWork,
        TimeProvider timeProvider,
        ILogger<EmployeeCreateUseCase> logger)
    {
        _identityManager = identityManager;
        _employeeRepository = employeeRepository;
        _unitOfWork = unitOfWork;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<Result<EmployeeId>> ExecuteAsync(
        EmployeeCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var nameResult = PersonName.Create(request.FirstName, request.LastName);
        if (nameResult.IsFailure)
        {
            return nameResult.Error;
        }

        var roles = request.Roles
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (roles.Length == 0)
        {
            return Error.Validation("employee.roles_required", "At least one role must be assigned.");
        }

        var rolesValidation = await _identityManager.ValidateRolesExistAsync(roles, cancellationToken);
        if (rolesValidation.IsFailure)
        {
            return rolesValidation.Error;
        }

        var userResult = await _identityManager.CreateUserAsync(
            request.Email.Trim(),
            request.Password,
            roles,
            cancellationToken);

        if (userResult.IsFailure)
        {
            return userResult.Error;
        }

        var userId = userResult.Value;

        var employeeResult = Employee.Create(userId, nameResult.Value, _timeProvider.GetUtcNow());
        if (employeeResult.IsFailure)
        {
            await TryCompensateUserAsync(userId, cancellationToken);
            return employeeResult.Error;
        }

        var employee = employeeResult.Value;

        try
        {
            _employeeRepository.Add(employee);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var claims = new Dictionary<string, string>
            {
                [IdentityConstants.Claims.EmployeeId] = employee.Id.ToString(),
                [IdentityConstants.Claims.UserId] = userId.ToString()
            };

            var claimsResult = await _identityManager.AddUserClaimsAsync(userId, claims, cancellationToken);
            if (claimsResult.IsFailure)
            {
                await TryCompensateEmployeeAndUserAsync(employee, userId, cancellationToken);
                return claimsResult.Error;
            }

            return employee.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected failure while creating employee for user {UserId}. Rolling back.", userId);
            await TryCompensateEmployeeAndUserAsync(employee, userId, cancellationToken);
            return Error.Unexpected("employee.create_failed", "Unable to create employee record.");
        }
    }

    private async Task TryCompensateUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var deleteResult = await _identityManager.DeleteUserAsync(userId, cancellationToken);
        if (deleteResult.IsFailure)
        {
            _logger.LogError(
                "Compensating rollback failed to delete identity user {UserId}: {ErrorCode} {ErrorDescription}",
                userId,
                deleteResult.Error.Code,
                deleteResult.Error.Description);
        }
    }

    private async Task TryCompensateEmployeeAndUserAsync(
        Employee employee,
        Guid userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var existing = await _employeeRepository.FindByIdAsync(employee.Id, cancellationToken);
            if (existing is not null)
            {
                _employeeRepository.Delete(existing);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Compensating rollback failed to remove employee {EmployeeId}.", employee.Id);
        }

        await TryCompensateUserAsync(userId, cancellationToken);
    }
}
