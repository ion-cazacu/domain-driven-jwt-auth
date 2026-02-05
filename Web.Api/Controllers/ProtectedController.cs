using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Domain.Identity;

namespace Web.Api.Controllers;

[Authorize(Policy = RoleConstants.Admin)]
[Route("api/[controller]/")]
[ApiController]
public class ProtectedController : ControllerBase
{
    [HttpGet]
    public IActionResult Home()
    {
        return new OkObjectResult(new { result = true });
    }
}
