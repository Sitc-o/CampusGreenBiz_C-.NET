using CampusGreenBiz.Domain.Entities;

namespace CampusGreenBiz.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Vendor> Vendors { get; }
    IRepository<Product> Products { get; }
    IRepository<ProductCategory> ProductCategories { get; }
    IRepository<ProductImage> ProductImages { get; }
    IRepository<Order> Orders { get; }
    IRepository<OrderItem> OrderItems { get; }
    IRepository<Transaction> Transactions { get; }
    IRepository<Post> Posts { get; }
    IRepository<PostInteraction> PostInteractions { get; }
    IRepository<PointTransaction> PointTransactions { get; }
    IRepository<Voucher> Vouchers { get; }
    IRepository<VoucherRedemption> VoucherRedemptions { get; }
    IRepository<RevenueShare> RevenueShares { get; }
    Task<int> SaveChangesAsync();
}
