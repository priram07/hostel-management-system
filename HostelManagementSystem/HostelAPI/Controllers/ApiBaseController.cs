using HostelAPI.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    public abstract class ApiBaseController : ControllerBase
    {

        protected IActionResult Fail(ServiceResult result)
        {
            return result.NotFound ? NotFound(result.Error) : BadRequest(result.Error);
        }
    }
}
