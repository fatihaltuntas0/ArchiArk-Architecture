using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public abstract class BaseApiController : ControllerBase
    {
        protected ActionResult<BaseResult<T>> ToActionResult<T>(BaseResult<T> result)
        {
            if (result.IsSuccessful) return Ok(result);

            return result.ErrorType switch
            {
                ErrorType.NotFound => NotFound(result),
                ErrorType.Conflict => Conflict(result),
                ErrorType.Unauthorized => Unauthorized(result),
                _ => BadRequest(result)
            };
        }
    }
}
