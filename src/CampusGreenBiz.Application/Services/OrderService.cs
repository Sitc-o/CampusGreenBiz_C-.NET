using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Orders;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGamificationService _gamificationService;
    private readonly IRevenueService _revenueService;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IGamificationService gamificationService, IRevenueService revenueService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _gamificationService = gamificationService;
        _revenueService = revenueService;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderResponseDto>> CheckoutAsync(Guid customerId, CreateOrderDto dto)
    {
        if (!dto.Items.Any()) return ApiResponse<OrderResponseDto>.ErrorResponse("Giỏ hàng trống");

        var customer = await _unitOfWork.Users.GetByIdAsync(customerId);
        if (customer == null) return ApiResponse<OrderResponseDto>.ErrorResponse("Khách hàng không tồn tại");

        // Validate products and get actual prices
        var productIds = dto.Items.Select(i => i.ProductId).ToList();
        var products = (await _unitOfWork.Products.FindAsync(p => productIds.Contains(p.Id))).ToList();

        if (products.Count != productIds.Count)
        {
            return ApiResponse<OrderResponseDto>.ErrorResponse("Một số sản phẩm không tồn tại hoặc đã bị xóa");
        }

        // Must all belong to same vendor (simplified assumption for MVP)
        var vendorId = products.First().VendorId;
        if (products.Any(p => p.VendorId != vendorId))
        {
            return ApiResponse<OrderResponseDto>.ErrorResponse("Các sản phẩm phải thuộc cùng một gian hàng");
        }

        decimal subTotal = 0;
        var orderItems = new List<OrderItem>();

        foreach (var itemDto in dto.Items)
        {
            var product = products.First(p => p.Id == itemDto.ProductId);
            var unitPrice = product.SalePrice ?? product.Price;
            var totalPrice = unitPrice * itemDto.Quantity;

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = unitPrice,
                Quantity = itemDto.Quantity,
                TotalPrice = totalPrice
            });

            if (product.StockQuantity < itemDto.Quantity)
            {
                return ApiResponse<OrderResponseDto>.ErrorResponse($"Sản phẩm '{product.Name}' không đủ số lượng trong kho");
            }

            subTotal += totalPrice;
            
            // Update stock
            product.StockQuantity -= itemDto.Quantity;
            product.SoldCount += itemDto.Quantity;
            _unitOfWork.Products.Update(product);
        }

        var order = new Order
        {
            OrderCode = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
            CustomerId = customerId,
            VendorId = vendorId,
            SubTotal = subTotal,
            TaxAmount = 0, // Simplified
            ShippingFee = 0, // Simplified
            TotalAmount = subTotal,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Unpaid,
            ShippingAddress = dto.ShippingAddress,
            Note = dto.Note,
            Items = orderItems
        };

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        var responseDto = _mapper.Map<OrderResponseDto>(order);
        return ApiResponse<OrderResponseDto>.SuccessResponse(responseDto);
    }

    public async Task<ApiResponse<List<OrderResponseDto>>> GetOrdersByCustomerAsync(Guid customerId)
    {
        var orders = await _unitOfWork.Orders.FindAsync(o => o.CustomerId == customerId);
        // Note: Generic FindAsync doesn't Include navigation properties natively in our simple repo.
        // For real-world, we'd add eager loading. Let's just map what we have.
        var dtos = _mapper.Map<List<OrderResponseDto>>(orders.OrderByDescending(o => o.CreatedAt));
        return ApiResponse<List<OrderResponseDto>>.SuccessResponse(dtos);
    }

    public async Task<ApiResponse<OrderResponseDto>> GetOrderByIdAsync(Guid orderId, Guid userId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return ApiResponse<OrderResponseDto>.ErrorResponse("Không tìm thấy đơn hàng");

        var isVendorUser = (await _unitOfWork.Vendors.FindAsync(v => v.UserId == userId && v.Id == order.VendorId)).Any();
        
        if (order.CustomerId != userId && !isVendorUser)
        {
            return ApiResponse<OrderResponseDto>.ErrorResponse("Bạn không có quyền xem đơn hàng này");
        }

        return ApiResponse<OrderResponseDto>.SuccessResponse(_mapper.Map<OrderResponseDto>(order));
    }

    public async Task<ApiResponse<bool>> UpdateOrderStatusAsync(Guid vendorUserId, Guid orderId, string statusStr)
    {
        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        if (vendor == null) return ApiResponse<bool>.ErrorResponse("Chưa đăng ký Vendor");

        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null || order.VendorId != vendor.Id)
            return ApiResponse<bool>.ErrorResponse("Không tìm thấy đơn hàng hoặc không có quyền");

        if (!Enum.TryParse<OrderStatus>(statusStr, out var status))
            return ApiResponse<bool>.ErrorResponse("Trạng thái không hợp lệ");

        order.Status = status;
        _unitOfWork.Orders.Update(order);

        // If completed, trigger gamification & revenue sharing
        if (status == OrderStatus.Completed)
        {
            await _revenueService.CreateRevenueShareAsync(order.Id);
            
            // Gamification: Earn 1 point per 100,000 VND
            var pointsEarned = (int)(order.TotalAmount / 100000);
            if (pointsEarned > 0)
            {
                await _gamificationService.AwardPointsAsync(
                    order.CustomerId, 
                    pointsEarned, 
                    $"Thưởng mua hàng đơn {order.OrderCode}", 
                    "order", 
                    order.Id);
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true);
    }

    public async Task<ApiResponse<List<OrderResponseDto>>> GetOrdersByVendorAsync(Guid vendorUserId)
    {
        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        if (vendor == null) return ApiResponse<List<OrderResponseDto>>.ErrorResponse("Chưa đăng ký Vendor");

        var orders = await _unitOfWork.Orders.FindAsync(o => o.VendorId == vendor.Id);
        var dtos = _mapper.Map<List<OrderResponseDto>>(orders.OrderByDescending(o => o.CreatedAt));
        return ApiResponse<List<OrderResponseDto>>.SuccessResponse(dtos);
    }
}
