using ForumApp.Core.Models.Comment;
using System.ComponentModel.DataAnnotations;
using ForumApp.Common; 

namespace ForumApp.Core.Models.Discussion
{
    public class DiscussionViewModel
    {
        [Required] 
        public int Id { get; set; }

        [Required] 
        public string Title { get; set; } = string.Empty; 

        public string? Description { get; set; } 

        public IEnumerable<CommentViewModel> Comments { get; set; } = new List<CommentViewModel>();

        [Required]
        [StringLength(ValidationConstants.Comment.TextMaxLength, 
            MinimumLength = ValidationConstants.Comment.TextMinLength)]
        [Display(Name = "Your Comment")] 
        public string CommentText { get; set; } = null!; 
    }
}
