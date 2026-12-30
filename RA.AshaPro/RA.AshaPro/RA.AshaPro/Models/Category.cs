using RA.AshaPro.Data;
using System.ComponentModel.DataAnnotations;

namespace RA.AshaPro.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "CategoryName")]
        public string? Name { get; set; }

        [Required]
        public string? AppUserId { get; set; }
        public virtual ApplicationUser? AppUser { get; set; }

        public virtual ICollection<Contact> Contacts { get; set; } = [];
    }
}
