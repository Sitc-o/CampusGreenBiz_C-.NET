using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Gian hàng: Viện nghiên cứu VNUF hoặc Doanh nghiệp đối tác (B2B)
/// </summary>
public class Vendor : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public decimal CommissionRate { get; set; } = 0.10m; // 10% platform fee
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<RevenueShare> RevenueShares { get; set; } = new List<RevenueShare>();
}
