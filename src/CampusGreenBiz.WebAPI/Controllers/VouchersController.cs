using System.Security.Claims;
using CampusGreenBiz.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VouchersController : ControllerBase
{
    private readonly IVoucherService _voucherService;

    public VouchersController(IVoucherService voucherService)
    {
        _voucherService = voucherService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableVouchers()
    {
        var result = await _voucherService.GetAvailableVouchersAsync();
        return Ok(result);
    }

    [HttpPost("{id}/redeem")]
    public async Task<IActionResult> RedeemVoucher(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _voucherService.RedeemVoucherAsync(userId, id);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
}
