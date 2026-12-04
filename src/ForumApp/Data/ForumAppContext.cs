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
        builder.ApplyConfiguration(new CommentConfiguration()); 
        builder.ApplyConfiguration(new VoteConfiguration()); 
        builder.ApplyConfiguration(new CountryConfiguration()); 
        builder.ApplyConfiguration(new ApplicationUserConfiguration()); 
        builder.ApplyConfiguration(new DiscussionConfiguration()); 
    }
}
