using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vendors;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Interfaces;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Application.Services;

public class VendorService : IVendorService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VendorService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<VendorDashboardDto>> GetDashboardAsync(Guid vendorUserId)
    {
        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        
        if (vendor == null) return ApiResponse<VendorDashboardDto>.ErrorResponse("Bạn không phải là Vendor");

        var orders = (await _unitOfWork.Orders.FindAsync(o => o.VendorId == vendor.Id)).ToList();
        var revenueShares = (await _unitOfWork.RevenueShares.FindAsync(r => r.VendorId == vendor.Id)).ToList();

        var dashboard = new VendorDashboardDto
        {
            Vendor = _mapper.Map<VendorDto>(vendor),
            TotalOrders = orders.Count,
            PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Processing),
            CompletedOrders = orders.Count(o => o.Status == OrderStatus.Completed),
            TotalRevenue = revenueShares.Sum(r => r.VendorAmount),
            MonthlyRevenue = revenueShares.Where(r => r.CreatedAt.Month == DateTime.UtcNow.Month && r.CreatedAt.Year == DateTime.UtcNow.Year).Sum(r => r.VendorAmount),
            PlatformFees = revenueShares.Sum(r => r.PlatformFee)
        };

        return ApiResponse<VendorDashboardDto>.SuccessResponse(dashboard);
    }

    public async Task<ApiResponse<List<VendorDto>>> GetAllVendorsAsync()
    {
        var vendors = (await _unitOfWork.Vendors.FindAsync(v => v.IsActive)).ToList();
        return ApiResponse<List<VendorDto>>.SuccessResponse(_mapper.Map<List<VendorDto>>(vendors));
    }

    public async Task<ApiResponse<VendorDto>> GetVendorByIdAsync(Guid vendorId)
    {
        var vendor = await _unitOfWork.Vendors.GetByIdAsync(vendorId);
        if (vendor == null) return ApiResponse<VendorDto>.ErrorResponse("Gian hàng không tồn tại");

        return ApiResponse<VendorDto>.SuccessResponse(_mapper.Map<VendorDto>(vendor));
    }
}
