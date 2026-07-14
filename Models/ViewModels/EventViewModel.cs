using System.ComponentModel.DataAnnotations;

namespace EventHub.MVC.Models.ViewModels
{
    public class EventViewModel
    {
        public string? Id { get; set; }

        [Required(ErrorMessage = "Event title is required")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be at least 3 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(5000, MinimumLength = 10, ErrorMessage = "Description must be at least 10 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required")]
        public DateTime Date { get; set; } = DateTime.Now.AddDays(7);

        [Required(ErrorMessage = "Location is required")]
        [StringLength(300, MinimumLength = 2, ErrorMessage = "Location must be at least 2 characters")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = "general";

        public string Status { get; set; } = "upcoming";
    }
}
