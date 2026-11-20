using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.UserDTOs;
using ArchiArk.Business.Services.UserServices;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<BaseResult<object>>> CreateUser(CreateUserDto createUserDto) => ToActionResult(await userService.CreateUserAsync(createUserDto));
    }
}
