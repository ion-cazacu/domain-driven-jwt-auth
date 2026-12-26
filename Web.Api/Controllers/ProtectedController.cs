using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Constants;

namespace Web.Api.Controllers;

/// <summary>
/// Sample protected endpoint demonstrating permission-based authorization.
/// </summary>
[Authorize(Policy = IdentityConstants.Permissions.Employees.View)]
[Route("api/protected")]
[ApiController]
public sealed class ProtectedController : ControllerBase
{
    /// <summary>
    /// Verifies that the caller holds <see cref="IdentityConstants.Permissions.Employees.View"/>.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public IActionResult Get()
    {
        return Ok(new { authorized = true });
    }
}
