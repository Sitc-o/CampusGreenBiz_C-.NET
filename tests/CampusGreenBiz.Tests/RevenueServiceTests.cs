using CampusGreenBiz.Application.Services;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;
using Moq;

namespace CampusGreenBiz.Tests;

public class RevenueServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly RevenueService _revenueService;

    public RevenueServiceTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _revenueService = new RevenueService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task CreateRevenueShareAsync_ShouldCalculateCorrectly()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var vendorId = Guid.NewGuid();
        
        var vendor = new Vendor { Id = vendorId, CommissionRate = 0.10m };
        var order = new Order { Id = orderId, VendorId = vendorId, TotalAmount = 100000 };

        _mockUnitOfWork.Setup(u => u.Orders.GetByIdAsync(orderId)).ReturnsAsync(order);
        _mockUnitOfWork.Setup(u => u.Vendors.GetByIdAsync(vendorId)).ReturnsAsync(vendor);

        RevenueShare savedRevenueShare = null!;
        _mockUnitOfWork.Setup(u => u.RevenueShares.AddAsync(It.IsAny<RevenueShare>()))
            .Callback<RevenueShare>(rs => savedRevenueShare = rs)
            .ReturnsAsync((RevenueShare rs) => rs);

        // Act
        await _revenueService.CreateRevenueShareAsync(orderId);

        // Assert
        Assert.NotNull(savedRevenueShare);
        Assert.Equal(100000m, savedRevenueShare.OrderAmount);
        Assert.Equal(0.10m, savedRevenueShare.CommissionRate);
        Assert.Equal(10000m, savedRevenueShare.PlatformFee); // 10% of 100,000
        Assert.Equal(90000m, savedRevenueShare.VendorAmount); // 100,000 - 10,000
        Assert.Equal(8000m, savedRevenueShare.TaxAmount); // 8% of 100,000
        
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
