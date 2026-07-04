namespace CampusGreenBiz.Application.DTOs.Posts;

public class PostDto
{
    public Guid Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public int LikeCount { get; set; }
    public int CommentCount { get; set; }
    public int ShareCount { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorAvatar { get; set; }
    public Guid AuthorId { get; set; }
    public Guid? TaggedProductId { get; set; }
    public string? TaggedProductName { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsLikedByCurrentUser { get; set; }
}
