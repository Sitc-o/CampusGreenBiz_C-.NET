namespace CampusGreenBiz.Application.DTOs.Vouchers;

public class VoucherDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? DiscountPercent { get; set; }
    public int PointCost { get; set; }
    public int RemainingQuantity { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string? PartnerName { get; set; }
}

public class RedeemVoucherResponseDto
{
    public string RedemptionCode { get; set; } = string.Empty;
    public string VoucherTitle { get; set; } = string.Empty;
    public int PointsSpent { get; set; }
    public int RemainingPoints { get; set; }
}
