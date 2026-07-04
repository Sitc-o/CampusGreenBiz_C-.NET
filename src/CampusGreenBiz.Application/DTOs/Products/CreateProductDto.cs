using System.ComponentModel.DataAnnotations;

namespace CampusGreenBiz.Application.DTOs.Products;

public class CreateProductDto
{
    [Required] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Required] [Range(0.01, double.MaxValue)] public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    [Required] [Range(0, int.MaxValue)] public int StockQuantity { get; set; }
    public string? ImageUrl { get; set; }
    [Required] public Guid CategoryId { get; set; }
}
