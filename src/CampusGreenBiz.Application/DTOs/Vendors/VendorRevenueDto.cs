namespace CampusGreenBiz.Application.DTOs.Vendors;

public class VendorRevenueDto
{
    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = string.Empty;
    public decimal TotalOrderAmount { get; set; }
    public decimal TotalPlatformFee { get; set; }
    public decimal TotalVendorAmount { get; set; }
    public decimal TotalTaxAmount { get; set; }
    public int TotalOrders { get; set; }
    public List<RevenueShareDto> RevenueDetails { get; set; } = new();
}

public class RevenueShareDto
{
    public Guid OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public decimal OrderAmount { get; set; }
    public decimal CommissionRate { get; set; }
    public decimal PlatformFee { get; set; }
    public decimal VendorAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public bool IsSettled { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SettledAt { get; set; }
}
