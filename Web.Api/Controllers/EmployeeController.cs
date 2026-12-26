using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Constants;
using Web.Api.Core.Domain.ValueObjects;
using Web.Api.Core.Dtos;
using Web.Api.Core.Dtos.Domain;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Extensions;
using Web.Api.Infrastructure.Auth.Authz;
using Web.Api.Models.Response;
using ApiEmployeeCreateRequest = Web.Api.Models.Request.EmployeeCreateRequest;

namespace Web.Api.Controllers;

/// <summary>
/// Employee management and self-service endpoints protected by permission and resource-scoped policies.
/// </summary>
[Route("api/employees")]
[ApiController]
[Authorize]
public sealed class EmployeeController : ControllerBase
{
    private readonly IEmployeeCreateUseCase _createUseCase;
    private readonly IEmployeeGetUseCase _getUseCase;
    private readonly IAuthorizationService _authorizationService;

    /// <summary>Initializes a new instance of <see cref="EmployeeController"/>.</summary>
    public EmployeeController(
        IEmployeeCreateUseCase createUseCase,
        IEmployeeGetUseCase getUseCase,
        IAuthorizationService authorizationService)
    {
        _createUseCase = createUseCase;
        _getUseCase = getUseCase;
        _authorizationService = authorizationService;
    }

    /// <summary>
    /// Creates a new employee record and linked identity account.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = IdentityConstants.Permissions.Employees.Create)]
    [ProducesResponseType<EmployeeCreatedResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EmployeeCreatedResponse>> Create(
        [FromBody] ApiEmployeeCreateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createUseCase.ExecuteAsync(
            new EmployeeCreateRequest(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password,
                request.Roles),
            cancellationToken);

        if (result.IsFailure)
        {
            return result.Error.ToProblemResult(HttpContext);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value.Value },
            new EmployeeCreatedResponse(result.Value));
    }

    /// <summary>
    /// Returns the employee profile belonging to the currently authenticated caller.
    /// </summary>
    [HttpGet("self")]
    [ProducesResponseType<EmployeeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetSelf(CancellationToken cancellationToken)
    {
        var employeeIdResult = EmployeeId.Parse(User.FindFirst(IdentityConstants.Claims.EmployeeId)?.Value);
        if (employeeIdResult.IsFailure)
        {
            return employeeIdResult.Error.ToProblemResult(HttpContext);
        }

        var result = await _getUseCase.ExecuteAsync(
            new EmployeeGetRequest(employeeIdResult.Value),
            cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.ToProblemResult(HttpContext);
    }

    /// <summary>
    /// Returns an employee profile when the caller owns the record or holds
    /// <see cref="IdentityConstants.Permissions.Employees.View"/>.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<EmployeeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EmployeeDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var employeeId = new EmployeeId(id);
        var authorization = await _authorizationService.AuthorizeAsync(
            User,
            employeeId,
            new EmployeeAccessRequirement());

        if (!authorization.Succeeded)
        {
            return Error.Forbidden("employee.access_denied", "You do not have permission to view this employee.")
                .ToProblemResult(HttpContext);
        }

        var result = await _getUseCase.ExecuteAsync(new EmployeeGetRequest(employeeId), cancellationToken);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.ToProblemResult(HttpContext);
    }
}
