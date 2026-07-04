using AutoMapper;
using CampusGreenBiz.Application.DTOs.Orders;
using CampusGreenBiz.Application.DTOs.Posts;
using CampusGreenBiz.Application.DTOs.Products;
using CampusGreenBiz.Application.DTOs.Users;
using CampusGreenBiz.Application.DTOs.Vendors;
using CampusGreenBiz.Application.DTOs.Vouchers;
using CampusGreenBiz.Domain.Entities;

namespace CampusGreenBiz.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor != null ? src.Vendor.Name : string.Empty));
        
        CreateMap<User, UserProfileDto>()
            .ForMember(dest => dest.PostCount, opt => opt.MapFrom(src => src.Posts.Count))
            .ForMember(dest => dest.OrderCount, opt => opt.MapFrom(src => src.Orders.Count));

        CreateMap<Vendor, VendorDto>()
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count));

        CreateMap<Voucher, VoucherDto>()
            .ForMember(dest => dest.RemainingQuantity, opt => opt.MapFrom(src => src.TotalQuantity - src.UsedQuantity));

        CreateMap<Post, PostDto>()
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.FullName))
            .ForMember(dest => dest.AuthorAvatar, opt => opt.MapFrom(src => src.Author.AvatarUrl))
            .ForMember(dest => dest.TaggedProductName, opt => opt.MapFrom(src => src.TaggedProduct != null ? src.TaggedProduct.Name : null));

        CreateMap<Order, OrderResponseDto>()
            .ForMember(dest => dest.VendorName, opt => opt.MapFrom(src => src.Vendor.Name))
            .ForMember(dest => dest.VietQRData, opt => opt.MapFrom(src => src.Transaction != null ? src.Transaction.VietQRData : null));

        CreateMap<OrderItem, OrderItemResponseDto>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
    }
}
