using ArchiArk.API.Security;
using ArchiArk.Business.Base;
using ArchiArk.Business.DTOs.TokenDTOs;
using ArchiArk.Business.DTOs.UserDTOs;
using ArchiArk.Business.Services.UserServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArchiArk.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUserService userService) : BaseApiController
    {
        [HttpPost("register")]
        public async Task<ActionResult<BaseResult<object>>> CreateUser(CreateUserDto createUserDto) => ToActionResult(await userService.CreateUserAsync(createUserDto));

        [AllowAnonymous]
        [HttpPost("register-visitor")]
        public async Task<ActionResult<BaseResult<object>>> RegisterVisitor(RegisterVisitorDto dto) => ToActionResult(await userService.RegisterVisitorAsync(dto));

        // Any logged-in user changes their OWN password (the id comes from the token); no panel permission needed
        [AuthenticatedOnly]
        [HttpPost("change-password")]
        public async Task<ActionResult<BaseResult<object>>> ChangePassword(ChangePasswordDto dto)
        {
            if (!User.TryGetIdentity(out var userId, out _, out _))
                return ToActionResult(BaseResult<object>.Fail("Oturum bilgileri okunamadı.", ErrorType.Unauthorized));

            return ToActionResult(await userService.ChangePasswordAsync(userId, dto));
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<BaseResult<TokenResponseDto>>> Login(LoginDto loginDto) => ToActionResult(await userService.LoginAsync(loginDto));

        [HttpGet]
        public async Task<ActionResult<BaseResult<List<ResultUserDto>>>> GetAllUsers() => ToActionResult(await userService.GetAllUsersAsync());
    }
}
