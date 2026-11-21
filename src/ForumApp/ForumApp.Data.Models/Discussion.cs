using ForumApp.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static ForumApp.Common.ValidationConstants.Discussion; 

namespace ForumApp.Data.Models
{
    public class Discussion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        [MaxLength(DescriptionMaxLength)] 
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [ForeignKey(nameof(CategoryId))]
        public Category Category { get; set; } = null!;

        [Required]
        public string OpenerUserId { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(OpenerUserId))] 
        public ApplicationUser OpenerUser { get; set; } = null!;

        public IEnumerable<Comment> Comments { get; set; } = new List<Comment>(); 
    }
}
