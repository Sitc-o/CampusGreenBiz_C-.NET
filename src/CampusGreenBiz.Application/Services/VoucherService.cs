using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vouchers;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class VoucherService : IVoucherService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VoucherService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<VoucherDto>>> GetAvailableVouchersAsync()
    {
        var vouchers = (await _unitOfWork.Vouchers.FindAsync(v => v.IsActive && v.ExpiryDate > DateTime.UtcNow && v.UsedQuantity < v.TotalQuantity)).ToList();
        return ApiResponse<List<VoucherDto>>.SuccessResponse(_mapper.Map<List<VoucherDto>>(vouchers));
    }

    public async Task<ApiResponse<RedeemVoucherResponseDto>> RedeemVoucherAsync(Guid userId, Guid voucherId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<RedeemVoucherResponseDto>.ErrorResponse("Người dùng không tồn tại");

        var voucher = await _unitOfWork.Vouchers.GetByIdAsync(voucherId);
        if (voucher == null || !voucher.IsActive || voucher.ExpiryDate <= DateTime.UtcNow)
        {
            return ApiResponse<RedeemVoucherResponseDto>.ErrorResponse("Voucher không tồn tại hoặc đã hết hạn");
        }

        if (voucher.UsedQuantity >= voucher.TotalQuantity)
        {
            return ApiResponse<RedeemVoucherResponseDto>.ErrorResponse("Voucher đã hết số lượng");
        }

        if (user.AvailablePoints < voucher.PointCost)
        {
            return ApiResponse<RedeemVoucherResponseDto>.ErrorResponse($"Bạn cần thêm {voucher.PointCost - user.AvailablePoints} điểm để đổi Voucher này");
        }

        // Deduct points
        user.AvailablePoints -= voucher.PointCost;
        _unitOfWork.Users.Update(user);

        // Point Transaction
        await _unitOfWork.PointTransactions.AddAsync(new PointTransaction
        {
            UserId = userId,
            Amount = -voucher.PointCost,
            Type = Domain.Enums.PointTransactionType.Spend,
            Description = $"Đổi Voucher {voucher.Title}",
            Source = "voucher_redeem",
            ReferenceId = voucher.Id
        });

        // Update voucher count
        voucher.UsedQuantity++;
        _unitOfWork.Vouchers.Update(voucher);

        // Generate redemption
        var code = $"{voucher.Code}-{Guid.NewGuid().ToString().Substring(0, 6).ToUpper()}";
        await _unitOfWork.VoucherRedemptions.AddAsync(new VoucherRedemption
        {
            UserId = userId,
            VoucherId = voucher.Id,
            RedemptionCode = code
        });

        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<RedeemVoucherResponseDto>.SuccessResponse(new RedeemVoucherResponseDto
        {
            RedemptionCode = code,
            VoucherTitle = voucher.Title,
            PointsSpent = voucher.PointCost,
            RemainingPoints = user.AvailablePoints
        });
    }
}
