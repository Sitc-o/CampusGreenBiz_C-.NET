using System.Reflection;
using CampusGreenBiz.Application.Interfaces;
using CampusGreenBiz.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CampusGreenBiz.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IPostService, PostService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IVendorService, VendorService>();
        services.AddScoped<IVoucherService, VoucherService>();
        services.AddScoped<IGamificationService, GamificationService>();
        services.AddScoped<IRevenueService, RevenueService>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
