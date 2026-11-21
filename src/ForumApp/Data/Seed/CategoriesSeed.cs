using ForumApp.Data.Models;

namespace ForumApp.Data.Seed
{
    public static class CategoriesSeed
    {
        public static IEnumerable<Category> Categories { get; set; } = new List<Category>()
        {
            new Category()
            { 
                Id = 1, 
                Name = "Business", 
                Description = "Category description" 
            },

            new Category()
            {
                Id = 2,
                Name = "Arts",
                Description = "Category description"
            },

            new Category()
            {
                Id = 3,
                Name = "Science",
                Description = "Category description"
            },

            new Category()
            {
                Id = 4,
                Name = "Sports",
                Description = "Category description"
            },

            new Category()
            {
                Id = 5,
                Name = "AI",
                Description = "Category description"
            },

            new Category()
            {
                Id = 6,
                Name = "Misc",
                Description = "Category description" 
            }
        }; 

    }
}
