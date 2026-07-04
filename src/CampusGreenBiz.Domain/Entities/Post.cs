using CampusGreenBiz.Domain.Common;

namespace CampusGreenBiz.Domain.Entities;

/// <summary>
/// Bài đăng cộng đồng (UGC - User Generated Content)
/// </summary>
public class Post : BaseEntity
{
    public Guid AuthorId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; } // image, video
    public int LikeCount { get; set; } = 0;
    public int CommentCount { get; set; } = 0;
    public int ShareCount { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    public Guid? TaggedProductId { get; set; }

    // Navigation
    public User Author { get; set; } = null!;
    public Product? TaggedProduct { get; set; }
    public ICollection<PostInteraction> Interactions { get; set; } = new List<PostInteraction>();
}
