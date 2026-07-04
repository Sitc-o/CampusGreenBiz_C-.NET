using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class GamificationService : IGamificationService
{
    private readonly IUnitOfWork _unitOfWork;

    public GamificationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AwardPointsAsync(Guid userId, int points, string description, string source, Guid? referenceId = null, string walletType = "main")
    {
        if (points <= 0) return;

        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return;

        var transaction = new PointTransaction
        {
            UserId = userId,
            Amount = points,
            Type = PointTransactionType.Earn,
            Description = description,
            Source = source,
            ReferenceId = referenceId,
            WalletType = walletType
        };

        await _unitOfWork.PointTransactions.AddAsync(transaction);

        user.TotalPoints += points;
        user.AvailablePoints += points;
        _unitOfWork.Users.Update(user);

        await _unitOfWork.SaveChangesAsync();
        await EvaluateTierAsync(userId);
    }

    public async Task EvaluateTierAsync(Guid userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user == null) return;

        var oldTier = user.Tier;
        var points = user.TotalPoints;

        if (points >= 1000) user.Tier = MemberTier.Diamond;
        else if (points >= 301) user.Tier = MemberTier.Gold;
        else if (points >= 101) user.Tier = MemberTier.Silver;
        else if (points >= 5) user.Tier = MemberTier.Bronze;
        else user.Tier = MemberTier.NewMember;

        if (user.Tier >= MemberTier.Gold)
        {
            user.IsVerified = true;
        }

        if (oldTier != user.Tier)
        {
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
