using System.ComponentModel.DataAnnotations;

namespace EcommerceMVC.Models
{
    public class LoginViewModel
    {
        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        // Return URL after successful login (optional)
        public string? ReturnUrl { get; set; }
    }
}
