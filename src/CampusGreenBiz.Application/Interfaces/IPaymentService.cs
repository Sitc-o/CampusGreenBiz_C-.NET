using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Payments;

namespace CampusGreenBiz.Application.Interfaces;

public interface IPaymentService
{
    Task<ApiResponse<VietQRResponseDto>> GenerateVietQRAsync(Guid userId, VietQRRequestDto dto);
    Task<ApiResponse<bool>> ConfirmPaymentAsync(Guid orderId, string transactionCode);
}
