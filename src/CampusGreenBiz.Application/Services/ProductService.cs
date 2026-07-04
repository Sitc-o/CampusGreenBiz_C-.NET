using AutoMapper;
using CampusGreenBiz.Application.DTOs.Common;
using CampusGreenBiz.Application.DTOs.Products;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;

namespace CampusGreenBiz.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PaginatedResult<ProductDto>>> GetProductsAsync(int page, int pageSize, Guid? categoryId = null, string? search = null)
    {
        var query = _unitOfWork.Products.Query();
        
        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);
            
        if (!string.IsNullOrEmpty(search))
            query = query.Where(p => p.Name.Contains(search));

        var total = query.Count();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        
        // Manual mapping for now due to lack of explicit Include in generic repo
        // In real app, we would add eager loading to generic repo
        var dtos = _mapper.Map<List<ProductDto>>(items);

        return await Task.FromResult(ApiResponse<PaginatedResult<ProductDto>>.SuccessResponse(new PaginatedResult<ProductDto>
        {
            Items = dtos,
            TotalCount = total,
            PageNumber = page,
            PageSize = pageSize
        }));
    }

    public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null) return ApiResponse<ProductDto>.ErrorResponse("Sản phẩm không tồn tại");
        
        return ApiResponse<ProductDto>.SuccessResponse(_mapper.Map<ProductDto>(product));
    }

    public async Task<ApiResponse<ProductDto>> CreateProductAsync(Guid vendorUserId, CreateProductDto dto)
    {
        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        
        if (vendor == null) return ApiResponse<ProductDto>.ErrorResponse("Vendor không tồn tại");

        var product = new Product
        {
            VendorId = vendor.Id,
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            SalePrice = dto.SalePrice,
            StockQuantity = dto.StockQuantity,
            ImageUrl = dto.ImageUrl
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<ProductDto>.SuccessResponse(_mapper.Map<ProductDto>(product));
    }

    public async Task<ApiResponse<ProductDto>> UpdateProductAsync(Guid vendorUserId, Guid productId, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null) return ApiResponse<ProductDto>.ErrorResponse("Sản phẩm không tồn tại");

        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        
        if (vendor == null || product.VendorId != vendor.Id) 
            return ApiResponse<ProductDto>.ErrorResponse("Không có quyền cập nhật sản phẩm này");

        if (dto.Name != null) product.Name = dto.Name;
        if (dto.Description != null) product.Description = dto.Description;
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.SalePrice.HasValue) product.SalePrice = dto.SalePrice.Value;
        if (dto.StockQuantity.HasValue) product.StockQuantity = dto.StockQuantity.Value;
        if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;
        if (dto.CategoryId.HasValue) product.CategoryId = dto.CategoryId.Value;
        if (dto.IsActive.HasValue) product.IsActive = dto.IsActive.Value;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<ProductDto>.SuccessResponse(_mapper.Map<ProductDto>(product));
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(Guid vendorUserId, Guid productId)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        if (product == null) return ApiResponse<bool>.ErrorResponse("Sản phẩm không tồn tại");

        var vendors = await _unitOfWork.Vendors.FindAsync(v => v.UserId == vendorUserId);
        var vendor = vendors.FirstOrDefault();
        
        if (vendor == null || product.VendorId != vendor.Id) 
            return ApiResponse<bool>.ErrorResponse("Không có quyền xóa sản phẩm này");

        product.IsActive = false; // Soft delete
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.SuccessResponse(true);
    }
}
