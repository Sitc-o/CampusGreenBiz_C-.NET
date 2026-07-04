using CampusGreenBiz.Domain.Common;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Đơn hàng thương mại
/// </summary>
public class Order : BaseEntity
{
    public string OrderCode { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid VendorId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingFee { get; set; } = 0;
    public decimal TotalAmount { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
    public string? ShippingAddress { get; set; }
    public string? Note { get; set; }

    // Navigation
    public User Customer { get; set; } = null!;
    public Vendor Vendor { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Transaction? Transaction { get; set; }
    public RevenueShare? RevenueShare { get; set; }
}
