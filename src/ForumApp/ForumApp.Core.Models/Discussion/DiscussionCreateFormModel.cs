using ForumApp.Core.Models.Category;
using System.ComponentModel.DataAnnotations;
using static ForumApp.Common.ValidationConstants.Discussion; 

namespace ForumApp.Core.Models.Discussion
{
    public class DiscussionCreateFormModel
    {
        [Required]
        [StringLength(TitleMaxLength, 
            MinimumLength = TitleMinLength)]
        public string Title { get; set; } = string.Empty; 

        [StringLength(DescriptionMaxLength, 
            MinimumLength = DescriptionMinLength)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Category")] 
        public int CategoryId { get; set; } 

        public IEnumerable<CategoryViewModel> Categories { get; set; } = new List<CategoryViewModel>();
    }
}
