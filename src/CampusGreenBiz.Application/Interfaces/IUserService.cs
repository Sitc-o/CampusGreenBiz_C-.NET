using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Users;

namespace CampusGreenBiz.Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<UserProfileDto>> GetProfileAsync(Guid userId);
    Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateUserDto dto);
    Task<ApiResponse<List<PointHistoryDto>>> GetPointHistoryAsync(Guid userId, string? walletType = null);
}
