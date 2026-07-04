namespace CampusGreenBiz.Application.DTOs.Vendors;

public class VendorDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public int ProductCount { get; set; }
    public bool IsActive { get; set; }
}

public class VendorDashboardDto
{
    public VendorDto Vendor { get; set; } = null!;
    public decimal TotalRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public decimal PlatformFees { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int CompletedOrders { get; set; }
}
