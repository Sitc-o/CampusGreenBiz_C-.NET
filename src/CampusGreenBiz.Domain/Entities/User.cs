using CampusGreenBiz.Domain.Common;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Người dùng hệ thống: Sinh viên, Vendor (Viện NC/DN), Admin
/// </summary>
public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? AvatarUrl { get; set; }
    public string? ZaloId { get; set; }
    public UserRole Role { get; set; } = UserRole.Customer;
    public MemberTier Tier { get; set; } = MemberTier.NewMember;
    public int TotalPoints { get; set; } = 0;
    public int AvailablePoints { get; set; } = 0;
    public bool IsVerified { get; set; } = false;
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Vendor? Vendor { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Post> Posts { get; set; } = new List<Post>();
    public ICollection<PostInteraction> PostInteractions { get; set; } = new List<PostInteraction>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
    public ICollection<VoucherRedemption> VoucherRedemptions { get; set; } = new List<VoucherRedemption>();
}
