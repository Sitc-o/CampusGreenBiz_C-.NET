using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Products;

namespace CampusGreenBiz.Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<PaginatedResult<ProductDto>>> GetProductsAsync(int page, int pageSize, Guid? categoryId = null, string? search = null);
    Task<ApiResponse<ProductDto>> GetProductByIdAsync(Guid id);
    Task<ApiResponse<ProductDto>> CreateProductAsync(Guid vendorUserId, CreateProductDto dto);
    Task<ApiResponse<ProductDto>> UpdateProductAsync(Guid vendorUserId, Guid productId, UpdateProductDto dto);
    Task<ApiResponse<bool>> DeleteProductAsync(Guid vendorUserId, Guid productId);
}
