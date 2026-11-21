using ForumApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ForumApp.Data.Configurations
{
    public class VoteConfiguration : IEntityTypeConfiguration<Vote>
    {
        public void Configure(EntityTypeBuilder<Vote> builder)
        {
            builder.HasKey(v => new { v.CommentId, v.VoterUserId });

            builder 
                .HasOne(v => v.Comment)
                .WithMany(c => c.Votes)
                .HasForeignKey(v => v.CommentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder 
                .HasOne(v => v.VoterUser)
                .WithMany(vu => vu.Votes)
                .HasForeignKey(v => v.VoterUserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
