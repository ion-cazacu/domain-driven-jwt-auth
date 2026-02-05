using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Domain.Identity;
using Web.Api.Core.Dtos.UseCaseRequest;
using Web.Api.Core.Interfaces.UseCases;
using Web.Api.Presenters;

namespace Web.Api.Controllers;

[Route("api/[controller]/")]
[ApiController]
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeCreateUseCase _employeeCreateUseCase;
    private readonly EmployeeCreatePresenter _employeeCreatePresenter;

    public EmployeeController(IEmployeeCreateUseCase employeeCreateUseCase,
                              EmployeeCreatePresenter employeeCreatePresenter)
    {
        _employeeCreateUseCase = employeeCreateUseCase;
        _employeeCreatePresenter = employeeCreatePresenter;
    }

    [Authorize(Policy = RoleConstants.Hr)]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] Models.Request.EmployeeCreateRequest request)
    {
        var createRequest = new EmployeeCreateRequest(request.FirstName, request.LastName, request.Email, request.Password, request.Roles);
        await _employeeCreateUseCase.Handle(createRequest, _employeeCreatePresenter);
        return _employeeCreatePresenter.ContentResult;
    }
}
