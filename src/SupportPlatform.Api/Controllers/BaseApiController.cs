using Microsoft.AspNetCore.Mvc;
using SupportPlatform.Domain.Common;

namespace SupportPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return result.Error.Code switch
        {
            "Error.NotFound" => NotFound(new { error = result.Error.Message }),
            "Error.Unauthorized" => Unauthorized(new { error = result.Error.Message }),
            "Auth.InvalidCredentials" => Unauthorized(new { error = result.Error.Message }),
            "Error.Validation" => BadRequest(new { error = result.Error.Message }),
            _ => BadRequest(new { error = result.Error.Message })
        };
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return BadRequest(new { error = result.Error.Message });
    }
}
