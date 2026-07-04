using CampusGreenBiz.Domain.Common;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Giao dịch thanh toán (VietQR)
/// </summary>
public class Transaction : BaseEntity
{
    public Guid OrderId { get; set; }
    public string TransactionCode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "VietQR";
    public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;
    public string? VietQRData { get; set; }
    public DateTime? PaidAt { get; set; }

    public Order Order { get; set; } = null!;
}
