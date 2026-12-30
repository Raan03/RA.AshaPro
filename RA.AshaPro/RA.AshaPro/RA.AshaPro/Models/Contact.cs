namespace RA.AshaPro.Models
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel;
    using Mono.TextTemplating;
    using RA.AshaPro.Data;

    public class Contact
    {
        private DateTimeOffset? _created;
        private DateTimeOffset? _birthDay;

        public int Id { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and maximum {1} characters.", MinimumLength = 2)]
        public string? LastName { get; set; }

        [Required]
        [Display(Name = "First Name")]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and maximum {1} characters.", MinimumLength = 2)]
        public string? FirstName { get; set; }

        [NotMapped]
        public string? FullName => $"{LastName} {FirstName}";

        [Display(Name = "Birthday")]
        [DataType(DataType.Date)]
        public DateTimeOffset? BirthDate
        {
            get => _birthDay;
            set => _birthDay = value?.ToUniversalTime();
        }

        [Required]
        [Display(Name = "Address")]
        public string? Address1 { get; set; }

        [Required]
        [Display(Name = "Address 2")]
        public string? Address2 { get; set; }
        
        [Required]
        public string City { get; set; }
        
        [Required]
        public State State { get; set; }

        [Required]
        [Display(Name = "Zip Code")]
        [DataType(DataType.PostalCode)]
        public string? Zipode { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone number")]
        public string? PhoneNumber { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTimeOffset? Created
        {
            get => _created;
            set => _created = value?.ToUniversalTime();
        }

        [Required]
        public string? AppUserId { get; set; }
        public virtual ApplicationUser? AppUser { get; set; }

        public Guid? ImageId { get; set; }
        public virtual ImageUpload? Image { get; set; }

        public virtual ICollection<Category> Categories { get; set; } = [];
    }
}
