using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CampusGreenBiz.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _unitOfWork.ProductCategories.FindAsync(c => c.IsActive);
        var result = categories.OrderBy(c => c.DisplayOrder).Select(c => new
        {
            c.Id,
            c.Name,
            c.Description,
            c.IconUrl
        });

        return Ok(ApiResponse<object>.SuccessResponse(result));
    }
}
