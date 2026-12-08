using ForumApp.Common;
using System.ComponentModel.DataAnnotations;

namespace ForumApp.Core.Models.Comment
{
    public class CommentUpdateModel
    {
        [Required] 
        public int Id { get; set; } 

        [Required]
        [StringLength(ValidationConstants.Comment.TextMaxLength,
           MinimumLength = ValidationConstants.Comment.TextMinLength)]
        [Display(Name = "Your Comment")]
        public string Text { get; set; } = string.Empty; 

        public string DiscussionTitle { get; set; } = string.Empty; 
    }
}
