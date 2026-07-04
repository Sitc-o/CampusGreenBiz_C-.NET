using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vendors;

namespace CampusGreenBiz.Application.Interfaces;

public interface IRevenueService
{
    Task CreateRevenueShareAsync(Guid orderId);
    Task<ApiResponse<VendorRevenueDto>> GetVendorRevenueAsync(Guid vendorId);
}
