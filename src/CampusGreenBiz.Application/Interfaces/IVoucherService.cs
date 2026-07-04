using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vouchers;

namespace CampusGreenBiz.Application.Interfaces;

public interface IVoucherService
{
    Task<ApiResponse<List<VoucherDto>>> GetAvailableVouchersAsync();
    Task<ApiResponse<RedeemVoucherResponseDto>> RedeemVoucherAsync(Guid userId, Guid voucherId);
}
