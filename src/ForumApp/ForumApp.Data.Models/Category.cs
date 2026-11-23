using System.ComponentModel.DataAnnotations;
using static ForumApp.Common.ValidationConstants.Category; 

namespace ForumApp.Data.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)] 
        public string Name { get; set; } = null!;

        [MaxLength(DescriptionMaxLength)] 
        public string? Description { get; set; } 

        public IEnumerable<Discussion> Discussions { get; set; } = new List<Discussion>(); 
    }
}
