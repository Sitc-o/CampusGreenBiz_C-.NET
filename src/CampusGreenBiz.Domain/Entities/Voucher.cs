using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Mã ưu đãi đổi bằng điểm thưởng
/// </summary>
public class Voucher : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? DiscountPercent { get; set; }
    public int PointCost { get; set; }
    public int TotalQuantity { get; set; }
    public int UsedQuantity { get; set; } = 0;
    public DateTime ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? PartnerName { get; set; }

    public ICollection<VoucherRedemption> Redemptions { get; set; } = new List<VoucherRedemption>();
}
