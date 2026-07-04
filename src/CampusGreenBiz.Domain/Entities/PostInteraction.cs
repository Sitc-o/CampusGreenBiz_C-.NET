using CampusGreenBiz.Domain.Common;
using CampusGreenBiz.Domain.Enums;

namespace CampusGreenBiz.Domain.Entities;

public class PostInteraction : BaseEntity
{
    public Guid PostId { get; set; }
    public Guid UserId { get; set; }
    public InteractionType Type { get; set; }
    public string? CommentText { get; set; }

    public Post Post { get; set; } = null!;
    public User User { get; set; } = null!;
}
