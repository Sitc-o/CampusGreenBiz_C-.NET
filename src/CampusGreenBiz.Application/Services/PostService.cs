using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Posts;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class PostService : IPostService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGamificationService _gamificationService;
    private readonly IMapper _mapper;

    public PostService(IUnitOfWork unitOfWork, IGamificationService gamificationService, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _gamificationService = gamificationService;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PaginatedResult<PostDto>>> GetFeedAsync(Guid? currentUserId, int page, int pageSize)
    {
        var query = _unitOfWork.Posts.Query().Where(p => p.IsActive).OrderByDescending(p => p.CreatedAt);
        
        var total = query.Count();
        var posts = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        var dtos = _mapper.Map<List<PostDto>>(posts);

        if (currentUserId.HasValue)
        {
            var userInteractions = await _unitOfWork.PostInteractions.FindAsync(i => i.UserId == currentUserId.Value && i.Type == InteractionType.Like);
            var likedPostIds = userInteractions.Select(i => i.PostId).ToHashSet();
            
            foreach (var dto in dtos)
            {
                dto.IsLikedByCurrentUser = likedPostIds.Contains(dto.Id);
            }
        }

        return ApiResponse<PaginatedResult<PostDto>>.SuccessResponse(new PaginatedResult<PostDto>
        {
            Items = dtos,
            TotalCount = total,
            PageNumber = page,
            PageSize = pageSize
        });
    }

    public async Task<ApiResponse<PostDto>> CreatePostAsync(Guid authorId, CreatePostDto dto)
    {
        var post = new Post
        {
            AuthorId = authorId,
            Content = dto.Content,
            MediaUrl = dto.MediaUrl,
            MediaType = dto.MediaType,
            TaggedProductId = dto.TaggedProductId
        };

        await _unitOfWork.Posts.AddAsync(post);
        await _unitOfWork.SaveChangesAsync();
        
        // Reward 2 points for creating a post
        await _gamificationService.AwardPointsAsync(authorId, 2, "Đăng bài viết mới", "post", post.Id);

        return ApiResponse<PostDto>.SuccessResponse(_mapper.Map<PostDto>(post));
    }

    public async Task<ApiResponse<bool>> LikePostAsync(Guid userId, Guid postId)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) return ApiResponse<bool>.ErrorResponse("Bài viết không tồn tại");

        var existingLikes = await _unitOfWork.PostInteractions.FindAsync(i => i.PostId == postId && i.UserId == userId && i.Type == InteractionType.Like);
        
        if (existingLikes.Any())
        {
            // Unlike
            var like = existingLikes.First();
            _unitOfWork.PostInteractions.Delete(like);
            post.LikeCount = Math.Max(0, post.LikeCount - 1);
        }
        else
        {
            // Like
            await _unitOfWork.PostInteractions.AddAsync(new PostInteraction
            {
                PostId = postId,
                UserId = userId,
                Type = InteractionType.Like
            });
            post.LikeCount++;
            
            // Reward 1 point for liking
            await _gamificationService.AwardPointsAsync(userId, 1, "Thích bài viết", "interaction", postId);
        }

        _unitOfWork.Posts.Update(post);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true);
    }

    public async Task<ApiResponse<bool>> CommentOnPostAsync(Guid userId, Guid postId, string commentText)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) return ApiResponse<bool>.ErrorResponse("Bài viết không tồn tại");

        await _unitOfWork.PostInteractions.AddAsync(new PostInteraction
            {
                PostId = postId,
                UserId = userId,
                Type = InteractionType.Comment,
                CommentText = commentText
            });
        
        post.CommentCount++;
        _unitOfWork.Posts.Update(post);
        
        // Reward 2 points for commenting
        await _gamificationService.AwardPointsAsync(userId, 2, "Bình luận bài viết", "interaction", postId);

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true);
    }

    public async Task<ApiResponse<bool>> SharePostAsync(Guid userId, Guid postId)
    {
        var post = await _unitOfWork.Posts.GetByIdAsync(postId);
        if (post == null) return ApiResponse<bool>.ErrorResponse("Bài viết không tồn tại");

        await _unitOfWork.PostInteractions.AddAsync(new PostInteraction
            {
                PostId = postId,
                UserId = userId,
                Type = InteractionType.Share
            });
            
        post.ShareCount++;
        _unitOfWork.Posts.Update(post);
        
        // Reward 3 points for sharing
        await _gamificationService.AwardPointsAsync(userId, 3, "Chia sẻ bài viết", "interaction", postId);

        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<bool>.SuccessResponse(true);
    }
}
