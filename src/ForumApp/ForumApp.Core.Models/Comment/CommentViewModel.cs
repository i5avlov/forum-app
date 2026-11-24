using ForumApp.Core.Models.User;
using ForumApp.Core.Models.Vote;

namespace ForumApp.Core.Models.Comment
{
    public class CommentViewModel
    {
        public int Id { get; set; }

        public string Text { get; set; } = null!;

        public UserViewModel AuthorUser { get; set; } = null!;

        public VoteViewModel? Votes { get; set; } 
    }
}
