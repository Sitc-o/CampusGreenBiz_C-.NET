using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Chia sẻ doanh thu: Sàn - Vendor - Thuế
/// </summary>
public class RevenueShare : BaseEntity
{
    public Guid OrderId { get; set; }
    public Guid VendorId { get; set; }
    public decimal OrderAmount { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal VendorAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public bool IsSettled { get; set; } = false;
    public DateTime? SettledAt { get; set; }

    public Order Order { get; set; } = null!;
    public Vendor Vendor { get; set; } = null!;
}
