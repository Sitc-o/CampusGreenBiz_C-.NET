using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Posts;

namespace CampusGreenBiz.Application.Interfaces;

public interface IPostService
{
    Task<ApiResponse<PaginatedResult<PostDto>>> GetFeedAsync(Guid? currentUserId, int page, int pageSize);
    Task<ApiResponse<PostDto>> CreatePostAsync(Guid authorId, CreatePostDto dto);
    Task<ApiResponse<bool>> LikePostAsync(Guid userId, Guid postId);
    Task<ApiResponse<bool>> CommentOnPostAsync(Guid userId, Guid postId, string commentText);
    Task<ApiResponse<bool>> SharePostAsync(Guid userId, Guid postId);
}
