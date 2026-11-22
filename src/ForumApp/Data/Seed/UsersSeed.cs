using ForumApp.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace ForumApp.Data.Seed
{
    public static class UsersSeed 
    {
        public static IEnumerable<ApplicationUser> Users { get; set; } = new List<ApplicationUser>()
        {
            new ApplicationUser()
            {
                Id = "707e60ab-9fb8-4216-af05-fdc9ba46f12f",
                FirstName = "Ivan",
                LastName = "Ivanov",
                Birthdate = DateOnly.FromDateTime(DateTime.Now.AddYears(-18).AddDays(-5)),
                CountryId = 1
            },

            new ApplicationUser()
            {
                Id = "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                FirstName = "Marina",
                LastName = "Marinova",
                Birthdate = DateOnly.FromDateTime(DateTime.Now.AddYears(-37).AddDays(15)),
                CountryId = 4
            },

            new ApplicationUser()
            {
                Id = "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                FirstName = "Stancho",
                LastName = "Stanchev",
                Birthdate = DateOnly.FromDateTime(DateTime.Now.AddYears(-63).AddDays(5)),
                CountryId = 2
            }
        };

        public static void AddUserData()
        {
            string password = "parola"; 
            PasswordHasher<ApplicationUser> passwordHasher = new PasswordHasher<ApplicationUser>(); 

            for (var i = 0; i < Users.Count(); i++)
            {
                ApplicationUser user = Users.ElementAt(i);
                string email = user.FirstName.ToLower() + "@softuni.bg"; 

                user.Email = email; 
                user.NormalizedEmail = email.ToUpper();
                user.UserName = email;
                user.NormalizedUserName = email.ToUpper();
                user.EmailConfirmed = true; 
                user.PasswordHash = passwordHasher.HashPassword(user, password);
                user.SecurityStamp = Guid.NewGuid().ToString("D"); 
            }
        }

        public static IEnumerable<ApplicationUser> Seed()
        {
            AddUserData(); 
            return Users; 
        }
    }
}
