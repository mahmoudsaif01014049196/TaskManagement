using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
            => _authService = authService;

        [HttpPost("register")]
        public async Task<GeneralResponse<AuthResponseDto>> Register([FromBody] RegisterDto dto)
        {
            return await _authService.RegisterAsync(dto);
        }

        [HttpPost("login")]
        public async Task<GeneralResponse<AuthResponseDto>> Login([FromBody] LoginDto dto)
        {
            return await _authService.LoginAsync(dto);
        }
    }
}
