using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Web.Api.Core.Constants;

namespace Web.Api.Controllers;

[Authorize(IdentityConstants.Permissions.Hr.View)]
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
