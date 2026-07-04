using System.Security.Claims;
using CampusGreenBiz.Application.DTOs.Posts;
using CampusGreenBiz.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PostsController : ControllerBase
{
    private readonly IPostService _postService;

    public PostsController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    public async Task<IActionResult> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        Guid? userId = userIdString != null ? Guid.Parse(userIdString) : null;
        
        var result = await _postService.GetFeedAsync(userId, page, pageSize);
        return Ok(result);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePost([FromBody] CreatePostDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _postService.CreatePostAsync(userId, dto);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
    [Authorize]
    [HttpPost("{id}/like")]
    public async Task<IActionResult> LikePost(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _postService.LikePostAsync(userId, id);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    public class CommentDto
    {
        public string Text { get; set; } = string.Empty;
    }

    [Authorize]
    [HttpPost("{id}/comment")]
    public async Task<IActionResult> CommentPost(Guid id, [FromBody] CommentDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _postService.CommentOnPostAsync(userId, id, dto.Text);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("{id}/share")]
    public async Task<IActionResult> SharePost(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _postService.SharePostAsync(userId, id);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
}
