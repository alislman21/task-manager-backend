using Microsoft.AspNetCore.Mvc;
using TaskManager.DTOs.RequestDTO;
using TaskManager.Services;

namespace TaskManager.Controllers  
{
    [ApiController]
    [Route("api/[controller]")]   
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;

        public AuthController(UserService userService)
        {
            _userService = userService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            try
            {
                var user = await _userService.RegisterAsync(dto);
                return Ok(new { message = "User registered successfully", user });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST: api/auth/login
        [HttpPost("login")] 
        public async Task<IActionResult> Login([FromBody] ReqLoginDto dto)
        {
            var user = await _userService.LoginAsync(dto);

            if (user == null)
            {
                return Unauthorized(new { error = "Invalid email or password" });
            }

            return Ok(user);
        }
    }
}
