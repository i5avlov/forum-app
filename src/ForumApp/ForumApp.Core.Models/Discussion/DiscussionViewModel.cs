using ForumApp.Core.Models.Comment;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Core.Models.Discussion
{
    public class DiscussionViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string? Description { get; set; } 

        public IEnumerable<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();

        [Required]
        [StringLength(2000, MinimumLength = 2)]
        [Display(Name = "Your Comment")] 
        public string Comment { get; set; } = null!; 
    }
}
