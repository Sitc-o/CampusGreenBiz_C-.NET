namespace CampusGreenBiz.Application.DTOs.Users;

public class PointHistoryDto
{
    public int Amount { get; set; }
    public string Type { get; set; } = string.Empty;
    public string WalletType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
