namespace CampusGreenBiz.Application.DTOs.Products;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public float AverageRating { get; set; }
    public int SoldCount { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string VendorName { get; set; } = string.Empty;
    public Guid VendorId { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsActive { get; set; }
}
