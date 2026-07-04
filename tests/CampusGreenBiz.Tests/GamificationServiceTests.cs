using CampusGreenBiz.Application.Services;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;
using Moq;

namespace CampusGreenBiz.Tests;

public class GamificationServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly GamificationService _gamificationService;

    public GamificationServiceTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _gamificationService = new GamificationService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task AwardPointsAsync_ShouldAddPoints_WhenUserExists()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, TotalPoints = 10, AvailablePoints = 10, Tier = MemberTier.Bronze };
        
        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync(user);
        
        _mockUnitOfWork.Setup(u => u.PointTransactions.AddAsync(It.IsAny<PointTransaction>()))
            .ReturnsAsync((PointTransaction pt) => pt);

        // Act
        await _gamificationService.AwardPointsAsync(userId, 5, "Test points", "test");

        // Assert
        Assert.Equal(15, user.TotalPoints);
        Assert.Equal(15, user.AvailablePoints);
        _mockUnitOfWork.Verify(u => u.Users.Update(user), Times.AtLeastOnce);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.AtLeastOnce);
    }

    [Fact]
    public async Task EvaluateTierAsync_ShouldPromoteToSilver_WhenPointsExceed100()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User { Id = userId, TotalPoints = 150, Tier = MemberTier.Bronze };
        
        _mockUnitOfWork.Setup(u => u.Users.GetByIdAsync(userId)).ReturnsAsync(user);

        // Act
        await _gamificationService.EvaluateTierAsync(userId);

        // Assert
        Assert.Equal(MemberTier.Silver, user.Tier);
        _mockUnitOfWork.Verify(u => u.Users.Update(user), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
    }
}
