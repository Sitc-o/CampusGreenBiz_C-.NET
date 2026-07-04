namespace CampusGreenBiz.Application.DTOs.Users;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = string.Empty;
    public string Tier { get; set; } = string.Empty;
    public int TotalPoints { get; set; }
    public int AvailablePoints { get; set; }
    public bool IsVerified { get; set; }
    public int PostCount { get; set; }
    public int OrderCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
