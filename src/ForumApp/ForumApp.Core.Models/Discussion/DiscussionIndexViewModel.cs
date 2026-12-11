using ForumApp.Core.Models.Category;
using ForumApp.Core.Models.User;

namespace ForumApp.Core.Models.Discussion
{
    public class DiscussionIndexViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int CommentsCount { get; set; }

        public UserViewModel OpenerUser { get; set; } = null!;

        public CategoryViewModel? Category { get; set; } 
    }
}
