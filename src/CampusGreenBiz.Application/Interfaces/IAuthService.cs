using CampusGreenBiz.Application.DTOs.Auth;
using CampusGreenBiz.Application.DTOs.Common;

namespace CampusGreenBiz.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request);
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request);
}
