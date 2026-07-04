using CampusGreenBiz.Domain.Common;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Lịch sử biến động điểm thưởng
/// </summary>
public class PointTransaction : BaseEntity
{
    public Guid UserId { get; set; }
    public int Amount { get; set; }
    public PointTransactionType Type { get; set; }
    public string WalletType { get; set; } = "main"; // main or promo
    public string Description { get; set; } = string.Empty;
    public string? Source { get; set; } // order, post, interaction, voucher_redeem
    public Guid? ReferenceId { get; set; } // OrderId, PostId, etc.

    public User User { get; set; } = null!;
}
