using ForumApp.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data
{
    public static class RolesConfig
    { 
        private static readonly string[] roleNames = ["User", "Moderator", "Admin"]; 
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
            foreach (var userEmail in userEmails)
            { 
                // Role "user" 
                string userRoleName = roleNames.ElementAt(0); 
                bool roleExists = roleManager.RoleExistsAsync(userRoleName) 
                    .GetAwaiter()
                    .GetResult();
                if (roleExists == false)
                {
                    CreateRole(roleManager, userRoleName); 
                }
                
                AddUserToRoleByEmail(userEmail, userRoleName, userManager);  
            }

            AddAdminUserToRoleByEmail(userEmails.ElementAt(2), userManager); 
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
            UserManager<ApplicationUser> userManager)
        {
            ApplicationUser? user = userManager.FindByEmailAsync(userEmail)
                    .GetAwaiter()
                    .GetResult();
            if (user == null)
            {
                throw new ArgumentNullException($"User {userEmail} not found."); 
            }
            bool userIsInRole = userManager.IsInRoleAsync(user, roleName)
                .GetAwaiter()
                .GetResult(); 
            if (userIsInRole == true)
            {
                return; 
            }
            IdentityResult identityResult = userManager.AddToRoleAsync(user, roleName)
                   .GetAwaiter()
                   .GetResult();
            if (identityResult.Succeeded == false)
            {
                throw new InvalidOperationException($"User {userEmail} was not added to role {roleName}."); 
            }
        }

        private static void AddAdminUserToRoleByEmail(
            string adminUserEmail,
            UserManager<ApplicationUser> userManager)
        {
            // Admin role name 
            string adminRoleName = roleNames.ElementAt(2);

            AddUserToRoleByEmail(adminUserEmail, adminRoleName, userManager);
        }
    }
}
