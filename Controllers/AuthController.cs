using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TimoteoBank.AuthService.API.DTOs;
using TimoteoBank.AuthService.API.Services.Interfaces;

namespace TimoteoBank.AuthService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
                var token = await _authService.LoginAsync(dto);
                return Ok(new { token });
        }

        //[Authorize]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto)
        {
            try
            {
                var token = await _authService.RegisterAsync(dto);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
