using HostelAPI.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    public abstract class ApiBaseController : ControllerBase
    {
        // Converts a failed service result into 404 or 400 with the message
        protected IActionResult Fail(ServiceResult result)
        {
            return result.NotFound ? NotFound(result.Error) : BadRequest(result.Error);
        }
    }
}
