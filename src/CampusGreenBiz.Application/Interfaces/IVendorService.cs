using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vendors;

namespace CampusGreenBiz.Application.Interfaces;

public interface IVendorService
{
    Task<ApiResponse<VendorDashboardDto>> GetDashboardAsync(Guid vendorUserId);
    Task<ApiResponse<List<VendorDto>>> GetAllVendorsAsync();
    Task<ApiResponse<VendorDto>> GetVendorByIdAsync(Guid vendorId);
}
