using AutoMapper;
using CampusGreenBiz.Application.DTOs.Orders;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Application.Services;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;
using Moq;
using System.Linq.Expressions;

namespace CampusGreenBiz.Tests;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IGamificationService> _mockGamificationService;
    private readonly Mock<IRevenueService> _mockRevenueService;
    private readonly Mock<IMapper> _mockMapper;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockGamificationService = new Mock<IGamificationService>();
        _mockRevenueService = new Mock<IRevenueService>();
        _mockMapper = new Mock<IMapper>();

        _orderService = new OrderService(
            _mockUnitOfWork.Object,
            _mockGamificationService.Object,
            _mockRevenueService.Object,
            _mockMapper.Object
        );
    }

    [Fact]
    public async Task CheckoutAsync_ShouldReturnError_WhenStockIsInsufficient()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var vendorId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        var customer = new User { Id = customerId };
        var product = new Product { Id = productId, VendorId = vendorId, Name = "Test Product", Price = 100, StockQuantity = 5 }; // Only 5 in stock

        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(customerId)).ReturnsAsync(customer);
        
        var products = new List<Product> { product };
        _mockUnitOfWork.Setup(u => u.Products.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
            .ReturnsAsync(products);

        var createDto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            Items = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = productId, Quantity = 10 } // Request 10
            }
        };

        // Act
        var result = await _orderService.CheckoutAsync(customerId, createDto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("không đủ số lượng", result.Message);
        _mockUnitOfWork.Verify(u => u.Orders.AddAsync(It.IsAny<Order>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrder_WhenValid()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var vendorId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        var customer = new User { Id = customerId };
        var product = new Product { Id = productId, VendorId = vendorId, Name = "Test Product", Price = 100, StockQuantity = 20 };

        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(customerId)).ReturnsAsync(customer);
        
        var products = new List<Product> { product };
        _mockUnitOfWork.Setup(u => u.Products.FindAsync(It.IsAny<Expression<Func<Product, bool>>>()))
            .ReturnsAsync(products);
            
        _mockUnitOfWork.Setup(u => u.Orders.AddAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order o) => o);

        _mockMapper.Setup(m => m.Map<OrderResponseDto>(It.IsAny<Order>())).Returns(new OrderResponseDto());

        var createDto = new CreateOrderDto
        {
            ShippingAddress = "Test Address",
            Items = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = productId, Quantity = 2 } // Request 2
            }
        };

        // Act
        var result = await _orderService.CheckoutAsync(customerId, createDto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(18, product.StockQuantity);
        _mockUnitOfWork.Verify(u => u.Orders.AddAsync(It.IsAny<Order>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
