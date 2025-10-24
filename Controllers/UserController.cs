using Microsoft.AspNetCore.Mvc;
using RentalSystem.DTOS;
using RentalSystem.Services;

namespace RentalSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(UserDto model)
        {
            return Ok(await _userService.SignUp(model));
        }

    }
}
