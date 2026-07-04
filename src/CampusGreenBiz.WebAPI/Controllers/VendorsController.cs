using System.Security.Claims;
using CampusGreenBiz.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorsController : ControllerBase
{
    private readonly IVendorService _vendorService;
    private readonly IRevenueService _revenueService;

    public VendorsController(IVendorService vendorService, IRevenueService revenueService)
    {
        _vendorService = vendorService;
        _revenueService = revenueService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllVendors()
    {
        var result = await _vendorService.GetAllVendorsAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetVendorById(Guid id)
    {
        var result = await _vendorService.GetVendorByIdAsync(id);
        if (!result.Success) return NotFound(result);
        return Ok(result);
    }

    [Authorize(Roles = "Vendor")]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _vendorService.GetDashboardAsync(userId);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
    [Authorize(Roles = "Vendor,Admin")]
    [HttpGet("{id}/revenue")]
    public async Task<IActionResult> GetRevenueReport(Guid id)
    {
        var result = await _revenueService.GetVendorRevenueAsync(id);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
}
