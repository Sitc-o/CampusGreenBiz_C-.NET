using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Sản phẩm xanh từ các Viện NC và DN đối tác
/// </summary>
public class Product : BaseEntity
{
    public Guid VendorId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int StockQuantity { get; set; } = 0;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public float AverageRating { get; set; } = 0;
    public int SoldCount { get; set; } = 0;

    // Navigation
    public Vendor Vendor { get; set; } = null!;
    public ProductCategory Category { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
