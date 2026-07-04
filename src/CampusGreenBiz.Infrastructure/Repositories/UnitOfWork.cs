using CampusGreenBiz.Domain.Entities;
using CampusGreenBiz.Domain.Interfaces;
using CampusGreenBiz.Infrastructure.Data;

namespace CampusGreenBiz.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new Repository<User>(_context);
        Vendors = new Repository<Vendor>(_context);
        Products = new Repository<Product>(_context);
        ProductCategories = new Repository<ProductCategory>(_context);
        ProductImages = new Repository<ProductImage>(_context);
        Orders = new Repository<Order>(_context);
        OrderItems = new Repository<OrderItem>(_context);
        Transactions = new Repository<Transaction>(_context);
        Posts = new Repository<Post>(_context);
        PostInteractions = new Repository<PostInteraction>(_context);
        PointTransactions = new Repository<PointTransaction>(_context);
        Vouchers = new Repository<Voucher>(_context);
        VoucherRedemptions = new Repository<VoucherRedemption>(_context);
        RevenueShares = new Repository<RevenueShare>(_context);
    }

    public IRepository<User> Users { get; private set; }
    public IRepository<Vendor> Vendors { get; private set; }
    public IRepository<Product> Products { get; private set; }
    public IRepository<ProductCategory> ProductCategories { get; private set; }
    public IRepository<ProductImage> ProductImages { get; private set; }
    public IRepository<Order> Orders { get; private set; }
    public IRepository<OrderItem> OrderItems { get; private set; }
    public IRepository<Transaction> Transactions { get; private set; }
    public IRepository<Post> Posts { get; private set; }
    public IRepository<PostInteraction> PostInteractions { get; private set; }
    public IRepository<PointTransaction> PointTransactions { get; private set; }
    public IRepository<Voucher> Vouchers { get; private set; }
    public IRepository<VoucherRedemption> VoucherRedemptions { get; private set; }
    public IRepository<RevenueShare> RevenueShares { get; private set; }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
