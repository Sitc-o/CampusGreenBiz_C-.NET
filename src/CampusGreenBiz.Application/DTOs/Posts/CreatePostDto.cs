using System.ComponentModel.DataAnnotations;

namespace CampusGreenBiz.Application.DTOs.Posts;

public class CreatePostDto
{
    [Required(ErrorMessage = "Nội dung bài viết là bắt buộc")]
    public string Content { get; set; } = string.Empty;
    public string? MediaUrl { get; set; }
    public string? MediaType { get; set; }
    public Guid? TaggedProductId { get; set; }
}
