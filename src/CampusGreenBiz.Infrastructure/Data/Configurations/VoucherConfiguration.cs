using CampusGreenBiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusGreenBiz.Infrastructure.Data.Configurations;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.DiscountAmount).HasColumnType("decimal(18,2)");
        builder.Property(v => v.DiscountPercent).HasColumnType("decimal(18,2)");
    }
}
