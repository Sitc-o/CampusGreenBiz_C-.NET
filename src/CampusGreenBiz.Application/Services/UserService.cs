using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Users;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<UserProfileDto>> GetProfileAsync(Guid userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<UserProfileDto>.ErrorResponse("Người dùng không tồn tại");

        return ApiResponse<UserProfileDto>.SuccessResponse(_mapper.Map<UserProfileDto>(user));
    }

    public async Task<ApiResponse<UserProfileDto>> UpdateProfileAsync(Guid userId, UpdateUserDto dto)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<UserProfileDto>.ErrorResponse("Người dùng không tồn tại");

        if (dto.FullName != null) user.FullName = dto.FullName;
        if (dto.Phone != null) user.Phone = dto.Phone;
        if (dto.AvatarUrl != null) user.AvatarUrl = dto.AvatarUrl;

        _unitOfWork.Users.Update(user);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<UserProfileDto>.SuccessResponse(_mapper.Map<UserProfileDto>(user));
    }

    public async Task<ApiResponse<List<PointHistoryDto>>> GetPointHistoryAsync(Guid userId, string? walletType = null)
    {
        var query = _unitOfWork.PointTransactions.Query().Where(pt => pt.UserId == userId);
        
        if (!string.IsNullOrEmpty(walletType))
        {
            query = query.Where(pt => pt.WalletType == walletType);
        }

        var history = query.OrderByDescending(pt => pt.CreatedAt).ToList();
        
        var dtos = history.Select(pt => new PointHistoryDto
        {
            Amount = pt.Amount,
            Type = pt.Type.ToString(),
            WalletType = pt.WalletType,
            Description = pt.Description,
            CreatedAt = pt.CreatedAt
        }).ToList();

        return await Task.FromResult(ApiResponse<List<PointHistoryDto>>.SuccessResponse(dtos));
    }
}
