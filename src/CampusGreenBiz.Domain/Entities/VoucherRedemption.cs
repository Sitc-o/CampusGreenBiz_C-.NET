using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

public class VoucherRedemption : BaseEntity
{
    public Guid UserId { get; set; }
    public Guid VoucherId { get; set; }
    public string RedemptionCode { get; set; } = string.Empty;
    public bool IsUsed { get; set; } = false;
    public DateTime? UsedAt { get; set; }

    public User User { get; set; } = null!;
    public Voucher Voucher { get; set; } = null!;
}
