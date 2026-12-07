using ForumApp.Common; 
using ForumApp.Core.Models.Comment;
using ForumApp.Core.Models.User;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Core.Models.Discussion
{
    public class DiscussionViewModel
    {
        [Required] 
        public int Id { get; set; }

        [Required] 
        public string Title { get; set; } = string.Empty; 

        public string? Description { get; set; }

        public UserViewModel? OpenerUser { get; set; } 

        public IEnumerable<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();

        [Required]
        public CommentFormModel CommentFormModel { get; set; } = null!;

        [Required]
        public string LoggedUserId { get; set; } = string.Empty; 
    }
}
