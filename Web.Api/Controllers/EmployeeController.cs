using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Web.Api.Core.Constants;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Infrastructure.Auth.Authz;
using Web.Api.Presenters;

namespace Web.Api.Controllers;

[Route("api/[controller]/")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeCreateUseCase _employeeCreateUseCase;
    private readonly EmployeeCreatePresenter _employeeCreatePresenter;
    private readonly IEmployeeGetUseCase _employeeGetUseCase;
    private readonly EmployeeGetPresenter _employeeGetPresenter;

    public EmployeeController(
        IEmployeeCreateUseCase employeeCreateUseCase,
        EmployeeCreatePresenter employeeCreatePresenter,
        IEmployeeGetUseCase employeeGetUseCase,
        EmployeeGetPresenter employeeGetPresenter)
    {
        _employeeCreateUseCase = employeeCreateUseCase;
        _employeeCreatePresenter = employeeCreatePresenter;
        _employeeGetUseCase = employeeGetUseCase;
        _employeeGetPresenter = employeeGetPresenter;
    }

    [Authorize(IdentityConstants.Permissions.Employee.Create)]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Models.Request.EmployeeCreateRequest request)
    {
        var createRequest = new EmployeeCreateRequest(request.FirstName, request.LastName, request.Email, request.Password, request.Roles);
        await _employeeCreateUseCase.Handle(createRequest, _employeeCreatePresenter);
        return _employeeCreatePresenter.ContentResult;
    }

    [Authorize]
    [HttpGet("self")]
    public async Task<ActionResult> GetSelf()
    {
        var employeeId = HttpContext.User.FindFirstValue(IdentityConstants.Claims.EmployeeId);
        await _employeeGetUseCase.Handle(new EmployeeGetRequest(employeeId), _employeeGetPresenter);
        return _employeeGetPresenter.ContentResult;
    }
}
