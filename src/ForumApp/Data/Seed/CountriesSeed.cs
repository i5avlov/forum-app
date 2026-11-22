using ForumApp.Data.Models;

namespace ForumApp.Data.Seed
{
    public static class AppUsersSeed
    {
        public static IEnumerable<Country> Countries { get; set; } = new List<Country>()
        {
            new Country()
            {
                Id = 1,
                Name = "Bulgaria"
            },

            new Country()
            {
                Id = 2,
                Name = "Finland"
            },

            new Country()
            {
                Id = 3,
                Name = "UK"
            },

            new Country()
            {
                Id = 4,
                Name = "OAE"
            },

            new Country()
            {
                Id = 5,
                Name = "Australia"
            }
        }; 
    }
}
