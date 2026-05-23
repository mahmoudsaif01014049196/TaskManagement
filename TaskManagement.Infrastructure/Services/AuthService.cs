using Microsoft.AspNetCore.Identity;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Auth;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IJwtService _jwtService;

        public AuthService(UserManager<IdentityUser> userManager, IJwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<GeneralResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var user = new IdentityUser
            {
                UserName = dto.Email,
                Email = dto.Email
            };

            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                return new GeneralResponse<AuthResponseDto>(
                    string.Join(", ", result.Errors.Select(e => e.Description)), false);

            return new GeneralResponse<AuthResponseDto>(new AuthResponseDto
            {
                Token = _jwtService.GenerateToken(user.Id, user.Email!),
                Email = user.Email!
            }, "Registered successfully", true);
        }

        public async Task<GeneralResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return new GeneralResponse<AuthResponseDto>("Invalid email or password.", false);

            var isValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isValid)
                return new GeneralResponse<AuthResponseDto>("Invalid email or password.", false);

            return new GeneralResponse<AuthResponseDto>(new AuthResponseDto
            {
                Token = _jwtService.GenerateToken(user.Id, user.Email!),
                Email = user.Email!
            }, "Login successful", true);
        }
    }
}
