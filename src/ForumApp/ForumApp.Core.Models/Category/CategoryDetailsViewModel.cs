using ForumApp.Core.Models.Discussion;

namespace ForumApp.Core.Models.Category
{
    public class CategoryDetailsViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public IEnumerable<DiscussionIndexViewModel> Discussions { get; set; } = new List<DiscussionIndexViewModel>(); 
    }
}
