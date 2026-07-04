using CampusGreenBiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusGreenBiz.Infrastructure.Data.Configurations;

public class VoucherRedemptionConfiguration : IEntityTypeConfiguration<VoucherRedemption>
{
    public void Configure(EntityTypeBuilder<VoucherRedemption> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.RedemptionCode).IsRequired().HasMaxLength(50);
        
        builder.HasIndex(v => v.RedemptionCode).IsUnique();

        builder.HasOne(v => v.User)
               .WithMany(u => u.VoucherRedemptions)
               .HasForeignKey(v => v.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Voucher)
               .WithMany(v => v.Redemptions)
               .HasForeignKey(v => v.VoucherId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
