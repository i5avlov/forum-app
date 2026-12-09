using ForumApp.Core.Services;
using ForumApp.Core.Services.Contracts;
using ForumApp.Data;
using ForumApp.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ForumApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Add DbContext 
            builder.Services.AddDbContext<ForumAppContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); 
            });

            // Add Identity 
            builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;

                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>() 
            .AddEntityFrameworkStores<ForumAppContext>();

            // Discussions service 
            builder.Services.AddScoped<IDiscussionsService, DiscussionsService>(); 
            // Comments service 
            builder.Services.AddScoped<ICommentsService, CommentsService>(); 
            // Votes service 
            builder.Services.AddScoped<IVotesService, VotesService>();
            // Countries service 
            builder.Services.AddScoped<ICountriesService, CountriesService>(); 
            // Categories service 
            builder.Services.AddScoped<ICategoriesService, CategoriesService>(); 
            
            var app = builder.Build();

            // Creating scope 
            using (var scope = app.Services.CreateScope())
            { 
                // Roles seeding 
                RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                RolesConfig.Seed(roleManager); 
                // Roles assigning to users 
                UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(); 
                RolesConfig.Assign(roleManager, userManager);  
            }; 
            

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // Razor page routes resolving 
            app.MapRazorPages(); 

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
