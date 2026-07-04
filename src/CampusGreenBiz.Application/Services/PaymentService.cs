using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Payments;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CampusGreenBiz.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderService _orderService;
    private readonly IConfiguration _config;

    public PaymentService(IUnitOfWork unitOfWork, IOrderService orderService, IConfiguration config)
    {
        _unitOfWork = unitOfWork;
        _orderService = orderService;
        _config = config;
    }

    public async Task<ApiResponse<VietQRResponseDto>> GenerateVietQRAsync(Guid userId, VietQRRequestDto dto)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);
        if (order == null || order.CustomerId != userId)
        {
            return ApiResponse<VietQRResponseDto>.ErrorResponse("Đơn hàng không hợp lệ");
        }

        if (order.PaymentStatus == PaymentStatus.Paid)
        {
            return ApiResponse<VietQRResponseDto>.ErrorResponse("Đơn hàng đã được thanh toán");
        }

        var bankId = _config["VietQRSettings:BankId"];
        var accountNo = _config["VietQRSettings:AccountNo"];
        var accountName = _config["VietQRSettings:AccountName"];
        var bankName = _config["VietQRSettings:BankName"];

        var transferContent = $"Thanh toan {order.OrderCode}";
        
        // Theo chuẩn VietQR (mock), format link tạo mã QR
        var qrUrl = $"https://img.vietqr.io/image/{bankId}-{accountNo}-compact2.jpg?amount={order.TotalAmount}&addInfo={Uri.EscapeDataString(transferContent)}&accountName={Uri.EscapeDataString(accountName!)}";

        // Save transaction
        var existingTx = (await _unitOfWork.Transactions.FindAsync(t => t.OrderId == order.Id)).FirstOrDefault();
        if (existingTx == null)
        {
            await _unitOfWork.Transactions.AddAsync(new Transaction
            {
                OrderId = order.Id,
                TransactionCode = $"TX-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                Amount = order.TotalAmount,
                PaymentMethod = "VietQR",
                VietQRData = qrUrl,
                Status = PaymentStatus.Unpaid
            });
            await _unitOfWork.SaveChangesAsync();
        }

        return ApiResponse<VietQRResponseDto>.SuccessResponse(new VietQRResponseDto
        {
            QRCodeUrl = qrUrl,
            BankAccount = accountNo!,
            BankName = bankName!,
            Amount = order.TotalAmount,
            TransferContent = transferContent,
            OrderCode = order.OrderCode
        });
    }

    public async Task<ApiResponse<bool>> ConfirmPaymentAsync(Guid orderId, string transactionCode)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        if (order == null) return ApiResponse<bool>.ErrorResponse("Không tìm thấy đơn hàng");

        var tx = (await _unitOfWork.Transactions.FindAsync(t => t.OrderId == orderId && t.TransactionCode == transactionCode)).FirstOrDefault();
        if (tx == null) return ApiResponse<bool>.ErrorResponse("Không tìm thấy giao dịch hợp lệ");

        tx.Status = PaymentStatus.Paid;
        tx.PaidAt = DateTime.UtcNow;
        _unitOfWork.Transactions.Update(tx);

        order.PaymentStatus = PaymentStatus.Paid;
        order.Status = OrderStatus.Processing; // Đã thanh toán -> Đang chuẩn bị hàng
        _unitOfWork.Orders.Update(order);

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true);
    }
}
