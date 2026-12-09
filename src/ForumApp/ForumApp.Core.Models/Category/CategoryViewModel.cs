namespace ForumApp.Core.Models.Category
{
    public class CategoryViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int DiscussionsCount { get; set; } 
    }
}
