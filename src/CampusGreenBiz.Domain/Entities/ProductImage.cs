using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 0;

    public Product Product { get; set; } = null!;
}
