using CampusGreenBiz.Application.DTOs.Payments;
using CampusGreenBiz.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("generate-vietqr")]
    public async Task<IActionResult> GenerateVietQR([FromBody] VietQRRequestDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
        var result = await _paymentService.GenerateVietQRAsync(userId, dto);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("confirm")]
    public async Task<IActionResult> ConfirmPayment([FromQuery] Guid orderId, [FromQuery] string transactionCode)
    {
        var result = await _paymentService.ConfirmPaymentAsync(orderId, transactionCode);
        if (!result.Success) return BadRequest(result);
        return Ok(result);
    }
}
