using Microsoft.AspNetCore.Mvc;
using ShopHub.Services.Interfaces;
using ShopHub.DTOs;

namespace ShopHub.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            var result = _authService.Register(dto);
            if (!result.IsSuccess)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var result = _authService.Login(dto);
            if (!result.IsSuccess)
                return Unauthorized(result.Message);

            return Ok(new
            {
                token = result.Token,
                role = result.Role
            });
        }
    }
}
