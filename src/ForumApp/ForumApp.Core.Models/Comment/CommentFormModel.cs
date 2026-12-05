using ForumApp.Common;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Core.Models.Comment
{
    public class CommentFormModel
    {
        [Required]
        [StringLength(ValidationConstants.Comment.TextMaxLength,
           MinimumLength = ValidationConstants.Comment.TextMinLength)]
        [Display(Name = "Your Comment")]
        public string CommentText { get; set; } = string.Empty; 

        [Required]
        public int DiscussionId { get; set; } 
    }
}
