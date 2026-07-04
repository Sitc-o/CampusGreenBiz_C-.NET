using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Vendors;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class RevenueService : IRevenueService
{
    private readonly IUnitOfWork _unitOfWork;

    public RevenueService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task CreateRevenueShareAsync(Guid orderId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return;

        var vendor = await _unitOfWork.Vendors.GetByIdAsync(order.VendorId);
        if (vendor == null) return;

        var orderAmount = order.TotalAmount;
        var commissionRate = vendor.CommissionRate;
        
        var platformFee = orderAmount * commissionRate;
        var vendorAmount = orderAmount - platformFee;
        var taxAmount = orderAmount * 0.08m; // 8% VAT

        var revenueShare = new RevenueShare
        {
            OrderId = orderId,
            VendorId = vendor.Id,
            OrderAmount = orderAmount,
            CommissionRate = commissionRate,
            PlatformFee = platformFee,
            VendorAmount = vendorAmount,
            TaxAmount = taxAmount
        };

        await _unitOfWork.RevenueShares.AddAsync(revenueShare);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<ApiResponse<VendorRevenueDto>> GetVendorRevenueAsync(Guid vendorId)
    {
        var vendor = await _unitOfWork.Vendors.GetByIdAsync(vendorId);
        if (vendor == null) return ApiResponse<VendorRevenueDto>.ErrorResponse("Gian hàng không tồn tại");

        var revenueShares = (await _unitOfWork.RevenueShares.FindAsync(r => r.VendorId == vendorId)).ToList();
        
        var dto = new VendorRevenueDto
        {
            VendorId = vendor.Id,
            VendorName = vendor.Name,
            TotalOrderAmount = revenueShares.Sum(r => r.OrderAmount),
            TotalPlatformFee = revenueShares.Sum(r => r.PlatformFee),
            TotalVendorAmount = revenueShares.Sum(r => r.VendorAmount),
            TotalTaxAmount = revenueShares.Sum(r => r.TaxAmount),
            TotalOrders = revenueShares.Count,
            RevenueDetails = revenueShares.OrderByDescending(r => r.CreatedAt).Select(r => new RevenueShareDto
            {
                OrderId = r.OrderId,
                OrderCode = r.Order?.OrderCode ?? string.Empty,
                OrderAmount = r.OrderAmount,
                CommissionRate = r.CommissionRate,
                PlatformFee = r.PlatformFee,
                VendorAmount = r.VendorAmount,
                TaxAmount = r.TaxAmount,
                IsSettled = r.IsSettled,
                CreatedAt = r.CreatedAt,
                SettledAt = r.SettledAt
            }).ToList()
        };

        return ApiResponse<VendorRevenueDto>.SuccessResponse(dto);
    }
}
