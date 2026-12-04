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
                Birthdate = DateOnly.FromDateTime(new DateTime(2008, 03, 21)),
                CountryId = 1, 
                PasswordHash = "AQAAAAIAAYagAAAAEDoeudc5H81ZRjaaRKmYTo4sPpNg1Ok+U43uizvcgYretwzN49ateDW52ohBLiECMw==",
                SecurityStamp = "b915b8ec-245b-49e8-86d9-b0e63149af7b", 
                ConcurrencyStamp = "2007fa3b-752e-4a35-82a6-ff6d60af3fcb" 
            },

            new ApplicationUser()
            {
                Id = "60d9f8d2-60be-4022-a21c-9cb348e2df32",
                FirstName = "Marina",
                LastName = "Marinova",
                Birthdate = DateOnly.FromDateTime(new DateTime(1989, 10, 02)), 
                CountryId = 4,
                PasswordHash = "AQAAAAIAAYagAAAAEHKTh6ANDtJrpTqC62VYq4yj36YTxIeJfoTkq2GJWkm/z5bSm7ZJBhTINqTG34h6Zg==",
                SecurityStamp = "7f6c54a4-ac56-43e1-aa1d-50e079841a7b", 
                ConcurrencyStamp = "441cdb1e-37a5-4501-b5ab-1df31502cbd6"
            },

            new ApplicationUser()
            {
                Id = "cf537215-9b9d-4190-aa15-47b12e0f2f19",
                FirstName = "Stancho",
                LastName = "Stanchev",
                Birthdate = DateOnly.FromDateTime(new DateTime(1963, 12, 10)), 
                CountryId = 2,
                PasswordHash = "AQAAAAIAAYagAAAAECw8g9hoYo/uxYBOqE6xWRdYuWdTOTXOCghw2N4YbZ9e+Zetda1+fOI9ZMxLtaQJNA==",
                SecurityStamp = "0fb547e5-bd54-4cc1-86e1-9c87cdc784cd", 
                ConcurrencyStamp = "8cc7a4fe-9be2-41df-a86c-874d9bff1008" 
            }
        };

        public static IEnumerable<ApplicationUser> Seed()
        {
            AddUserData(); 
            return Users; 
        }

        private static void AddUserData()
        {
            for (var i = 0; i < Users.Count(); i++)
            {
                ApplicationUser user = Users.ElementAt(i);
                string email = user.FirstName.ToLower() + "@softuni.bg";

                user.Email = email;
                user.NormalizedEmail = email.ToUpper();
                user.UserName = email;
                user.NormalizedUserName = email.ToUpper();
                user.EmailConfirmed = true;
            }
        }
    }
}
