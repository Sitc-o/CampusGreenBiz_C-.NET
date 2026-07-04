using CampusGreenBiz.Application.DTOs.Common;

namespace CampusGreenBiz.Application.Interfaces;

public interface IGamificationService
{
    Task AwardPointsAsync(Guid userId, int points, string description, string source, Guid? referenceId = null, string walletType = "main");
    Task EvaluateTierAsync(Guid userId);
}
