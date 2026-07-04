using System.Security.Claims;
using CampusGreenBiz.Application.DTOs.Users;
using CampusGreenBiz.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _userService.GetProfileAsync(userId);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _userService.UpdateProfileAsync(userId, dto);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
    [HttpGet("points/history")]
    public async Task<IActionResult> GetPointHistory([FromQuery] string? walletType = null)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _userService.GetPointHistoryAsync(userId, walletType);
        return Ok(result);
    }
}
