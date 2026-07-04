namespace CampusGreenBiz.Application.DTOs.Products;

public class UpdateProductDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int? StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? CategoryId { get; set; }
    public bool? IsActive { get; set; }
}
