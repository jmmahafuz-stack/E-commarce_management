using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class UpdateProfileViewModel
    {
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        // Optional - leave blank to keep existing password
        [MaxLength(100)]
        public string? Password { get; set; }
    }
}
