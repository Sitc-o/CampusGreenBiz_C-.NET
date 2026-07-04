using System.ComponentModel.DataAnnotations;

namespace CampusGreenBiz.Application.DTOs.Orders;

public class CreateOrderDto
{
    [Required] public List<OrderItemDto> Items { get; set; } = new();
    public string? ShippingAddress { get; set; }
    public string? Note { get; set; }
}

public class OrderItemDto
{
    [Required] public Guid ProductId { get; set; }
    [Required] [Range(1, 100)] public int Quantity { get; set; }
}
