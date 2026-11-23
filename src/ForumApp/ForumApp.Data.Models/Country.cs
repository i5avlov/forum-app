using System.ComponentModel.DataAnnotations;
using static ForumApp.Common.ValidationConstants.Country;

namespace ForumApp.Data.Models
{
    public class Country
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)] 
        public string Name { get; set; } = null!;

        public IEnumerable<ApplicationUser> Users { get; set; } = new List<ApplicationUser>(); 
    }
}
