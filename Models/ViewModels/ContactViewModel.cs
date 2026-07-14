using System.ComponentModel.DataAnnotations;

namespace EventHub.MVC.Models.ViewModels
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Your name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Subject must be at least 5 characters")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        [StringLength(5000, MinimumLength = 20, ErrorMessage = "Message must be at least 20 characters")]
        public string Message { get; set; } = string.Empty;
    }
}
