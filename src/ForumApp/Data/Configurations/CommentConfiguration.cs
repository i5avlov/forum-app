using ForumApp.Data.Models;
using ForumApp.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ForumApp.Data.Configurations
{
    public class CommentConfiguration : IEntityTypeConfiguration<Comment> 
    {
        public void Configure(EntityTypeBuilder<Comment> builder)
        {
            builder
                .HasOne(c => c.Discussion)
                .WithMany(d => d.Comments)
                .HasForeignKey(c => c.DiscussionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(CommentsSeed.Comments); 
        }
    }
}
