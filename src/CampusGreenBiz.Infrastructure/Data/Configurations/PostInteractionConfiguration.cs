using CampusGreenBiz.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusGreenBiz.Infrastructure.Data.Configurations;

public class PostInteractionConfiguration : IEntityTypeConfiguration<PostInteraction>
{
    public void Configure(EntityTypeBuilder<PostInteraction> builder)
    {
        builder.HasKey(p => p.Id);
        
        // Index for querying interactions
        builder.HasIndex(p => new { p.PostId, p.UserId, p.Type });

        builder.HasOne(p => p.Post)
               .WithMany(post => post.Interactions)
               .HasForeignKey(p => p.PostId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.User)
               .WithMany(u => u.PostInteractions)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict); // Prevent multiple cascade paths
    }
}
