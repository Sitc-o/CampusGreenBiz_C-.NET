using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Orders;

namespace CampusGreenBiz.Application.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderResponseDto>> CheckoutAsync(Guid customerId, CreateOrderDto dto);
    Task<ApiResponse<List<OrderResponseDto>>> GetOrdersByCustomerAsync(Guid customerId);
    Task<ApiResponse<OrderResponseDto>> GetOrderByIdAsync(Guid orderId, Guid userId);
    Task<ApiResponse<bool>> UpdateOrderStatusAsync(Guid vendorUserId, Guid orderId, string status);
    Task<ApiResponse<List<OrderResponseDto>>> GetOrdersByVendorAsync(Guid vendorUserId);
}
