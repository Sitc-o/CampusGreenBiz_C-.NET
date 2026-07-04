using CampusGreenBiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusGreenBiz.Infrastructure.Data.Configurations;

public class RevenueShareConfiguration : IEntityTypeConfiguration<RevenueShare>
{
    public void Configure(EntityTypeBuilder<RevenueShare> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.OrderAmount).HasColumnType("decimal(18,2)");
        builder.Property(r => r.CommissionRate).HasColumnType("decimal(18,2)");
        builder.Property(r => r.PlatformFee).HasColumnType("decimal(18,2)");
        builder.Property(r => r.VendorAmount).HasColumnType("decimal(18,2)");
        builder.Property(r => r.TaxAmount).HasColumnType("decimal(18,2)");

        builder.HasOne(r => r.Order)
               .WithOne(o => o.RevenueShare)
               .HasForeignKey<RevenueShare>(r => r.OrderId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Vendor)
               .WithMany(v => v.RevenueShares)
               .HasForeignKey(r => r.VendorId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
