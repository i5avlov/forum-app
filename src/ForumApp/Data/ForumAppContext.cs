using ForumApp.Data.Configurations;
using ForumApp.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ForumApp.Data;

public class ForumAppContext : IdentityDbContext<ApplicationUser> 
{
    public ForumAppContext() 
    {
    } 

    public ForumAppContext(DbContextOptions<ForumAppContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; } 

    public DbSet<Category> Categories { get; set; } 

    public DbSet<Discussion> Discussions { get; set; } 

    public DbSet<Comment> Comments { get; set; } 

    public DbSet<Vote> Votes { get; set; } 

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new CategoryConfiguration()); 

        builder.Entity<Comment>(entity =>
        {
            entity
                .HasOne(c => c.Discussion)
                .WithMany(d => d.Comments)
                .HasForeignKey(c => c.DiscussionId)
                .OnDelete(DeleteBehavior.NoAction); 
        });

        builder.Entity<Vote>(entity =>
        {
            entity.HasKey(v => new { v.CommentId, v.VoterUserId });

            entity
                .HasOne(v => v.Comment)
                .WithMany(c => c.Votes)
                .HasForeignKey(v => v.CommentId)
                .OnDelete(DeleteBehavior.NoAction); 

            entity
                .HasOne(v => v.VoterUser)
                .WithMany(vu => vu.Votes)
                .HasForeignKey(v => v.VoterUserId)
                .OnDelete(DeleteBehavior.NoAction); 
        }); 
    }
}
