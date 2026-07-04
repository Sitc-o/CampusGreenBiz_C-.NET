using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Enums;
using CampusGreenBiz.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusGreenBiz.Infrastructure.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@campusgreenbiz.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FullName = "Admin",
            Role = UserRole.Admin,
            IsActive = true,
            IsVerified = true
        };

        var vendorUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "vendor@vnuf.edu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Vendor@123"),
            FullName = "VNUF Vendor",
            Role = UserRole.Vendor,
            IsActive = true,
            IsVerified = true
        };

        var customer = new User
        {
            Id = Guid.NewGuid(),
            Email = "sinhvien@vnuf.edu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("SinhVien@123"),
            FullName = "Sinh Viên",
            Role = UserRole.Customer,
            IsActive = true,
            IsVerified = false
        };

        await context.Users.AddRangeAsync(admin, vendorUser, customer);

        var vendor = new Vendor
        {
            Id = Guid.NewGuid(),
            UserId = vendorUser.Id,
            Name = "Viện Công nghệ Sinh học Lâm nghiệp",
            CommissionRate = 0.10m,
            IsActive = true
        };

        await context.Vendors.AddAsync(vendor);

        var category1 = new ProductCategory { Id = Guid.NewGuid(), Name = "Chế phẩm sinh học" };
        var category2 = new ProductCategory { Id = Guid.NewGuid(), Name = "Tinh dầu thiên nhiên" };
        var category3 = new ProductCategory { Id = Guid.NewGuid(), Name = "Cây giống sinh thái" };
        var category4 = new ProductCategory { Id = Guid.NewGuid(), Name = "Đồ thủ công" };
        var category5 = new ProductCategory { Id = Guid.NewGuid(), Name = "Nông sản" };
        var category6 = new ProductCategory { Id = Guid.NewGuid(), Name = "Sách/Tài liệu" };

        await context.ProductCategories.AddRangeAsync(category1, category2, category3, category4, category5, category6);

        var products = new List<Product>
        {
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category2.Id, Name = "Tinh dầu Quế Yên Bái", Price = 80000, StockQuantity = 100 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category1.Id, Name = "Chế phẩm EM gốc", Price = 45000, StockQuantity = 200 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category3.Id, Name = "Cây giống Keo lai", Price = 15000, StockQuantity = 500 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category2.Id, Name = "Tinh dầu Sả chanh", Price = 65000, StockQuantity = 150 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category5.Id, Name = "Mật ong rừng VNUF", Price = 150000, StockQuantity = 50 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category5.Id, Name = "Trà hoa vàng", Price = 200000, StockQuantity = 80 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category4.Id, Name = "Túi vải tái chế", Price = 35000, StockQuantity = 300 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category6.Id, Name = "Cẩm nang lâm sinh", Price = 120000, StockQuantity = 120 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category3.Id, Name = "Giống thông Mã Vĩ", Price = 18000, StockQuantity = 1000 },
            new Product { Id = Guid.NewGuid(), VendorId = vendor.Id, CategoryId = category1.Id, Name = "Phân hữu cơ vi sinh", Price = 55000, StockQuantity = 400 }
        };

        await context.Products.AddRangeAsync(products);

        var vouchers = new List<Voucher>
        {
            new Voucher { Id = Guid.NewGuid(), Code = "NEWBIE", Title = "Giảm 10k cho người mới", DiscountAmount = 10000, PointCost = 50, TotalQuantity = 100, ExpiryDate = DateTime.UtcNow.AddMonths(1) },
            new Voucher { Id = Guid.NewGuid(), Code = "FREESHIP", Title = "Miễn phí vận chuyển", DiscountAmount = 25000, PointCost = 150, TotalQuantity = 50, ExpiryDate = DateTime.UtcNow.AddMonths(1) },
            new Voucher { Id = Guid.NewGuid(), Code = "GREEN20", Title = "Giảm 20% cho sản phẩm xanh", DiscountPercent = 20, PointCost = 200, TotalQuantity = 30, ExpiryDate = DateTime.UtcNow.AddMonths(1) },
            new Voucher { Id = Guid.NewGuid(), Code = "PARTNER", Title = "Ưu đãi đối tác", DiscountAmount = 50000, PointCost = 300, TotalQuantity = 20, ExpiryDate = DateTime.UtcNow.AddMonths(2) },
            new Voucher { Id = Guid.NewGuid(), Code = "SUPERVNUF", Title = "Giảm cực khủng 100k", DiscountAmount = 100000, PointCost = 500, TotalQuantity = 10, ExpiryDate = DateTime.UtcNow.AddDays(7) }
        };

        await context.Vouchers.AddRangeAsync(vouchers);

        await context.SaveChangesAsync();
    }
}
