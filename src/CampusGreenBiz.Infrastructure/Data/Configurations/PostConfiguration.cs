using CampusGreenBiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusGreenBiz.Infrastructure.Data.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Content).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.MediaUrl).HasMaxLength(500);
        builder.Property(p => p.MediaType).HasMaxLength(50);

        builder.HasOne(p => p.Author)
               .WithMany(u => u.Posts)
               .HasForeignKey(p => p.AuthorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.TaggedProduct)
               .WithMany()
               .HasForeignKey(p => p.TaggedProductId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}
