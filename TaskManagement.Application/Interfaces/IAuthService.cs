using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagement.Application.Common.Wrappers;
using TaskManagement.Application.DTOs.Auth;

namespace TaskManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<GeneralResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<GeneralResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
