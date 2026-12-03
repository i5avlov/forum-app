using ForumApp.Common;
using ForumApp.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data
{
    public static class RolesConfig
    {

        private static readonly string[] roleNames = Enum.GetNames<RoleNames>(); 
        private static readonly string[] userEmails = ["ivan@softuni.bg", "marina@softuni.bg", "stancho@softuni.bg"]; 

        public static void Seed(RoleManager<IdentityRole> roleManager)
        { 
            foreach (var roleName in roleNames)
            {
                bool roleExists = roleManager.RoleExistsAsync(roleName)
                    .GetAwaiter()
                    .GetResult(); 
                if (roleExists)
                {
                    continue; 
                }
                CreateRole(roleManager, roleName); 
            }

        }

        public static void Assign(
            RoleManager<IdentityRole> roleManager, 
            UserManager<ApplicationUser> userManager) 
        {
            // All users receive role "user" 
            foreach (var userEmail in userEmails)
            {
                // Role "user" 
                string userRoleName = RoleNames.User.ToString();  
                AddUserToRoleByEmail(userEmail, userRoleName, userManager, roleManager);  
            }

            // One user is assigned role "admin"
            AddUserToRoleByEmail(userEmails.Last(), RoleNames.Admin.ToString(), userManager, roleManager); 
        } 

        private static void CreateRole(
            RoleManager<IdentityRole> roleManager, 
            string roleName)
        {
            IdentityRole role = new IdentityRole(roleName);
            IdentityResult identityResult = roleManager.CreateAsync(role)
                .GetAwaiter()
                .GetResult();
            if (identityResult.Succeeded == false)
            {
                throw new InvalidOperationException($"Role {roleName} not created.");
            }
        }

        private static void AddUserToRoleByEmail(
            string userEmail,
            string roleName,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager) 
        { 
            // Find user by email 
            ApplicationUser? user = userManager.FindByEmailAsync(userEmail)
                .GetAwaiter()
                .GetResult(); 
            // No user with email 
            if (user == null)
            {
                throw new ArgumentNullException($"User {userEmail} not found."); 
            }
             
            bool roleExists = roleManager.RoleExistsAsync(roleName)
                .GetAwaiter()
                .GetResult();
            // Ensures the role exists
            if (roleExists == false)
            {
                CreateRole(roleManager, roleName);
            } 
            
            bool userIsInRole = userManager.IsInRoleAsync(user, roleName)
                .GetAwaiter()
                .GetResult();
            // User is already in role 
            if (userIsInRole == true)
            {
                return; 
            } 

            // User is put in role 
            IdentityResult identityResult = userManager.AddToRoleAsync(user, roleName)
                   .GetAwaiter()
                   .GetResult(); 
            // Error putting user in role 
            if (identityResult.Succeeded == false)
            {
                throw new InvalidOperationException($"User {userEmail} was not added to role {roleName}."); 
            }
        } 
    }
}
