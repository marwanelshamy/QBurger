using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QBurger.ViewModels.Admin
{
    public class OfferFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a product")]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        public List<SelectListItem> ProductOptions { get; set; } = new();

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Discounted price must be greater than 0")]
        [Display(Name = "Discounted Price (EGP)")]
        public decimal DiscountedPrice { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        [Display(Name = "End Date (optional)")]
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        // Multi-select checkboxes in the form, joined into "Fri,Sat" for storage
        [Display(Name = "Recurring Days (optional)")]
        public List<string> RecurringDays { get; set; } = new();

        [Display(Name = "Recurring Start Time (optional)")]
        [DataType(DataType.Time)]
        public TimeSpan? RecurringStartTime { get; set; }

        [Display(Name = "Recurring End Time (optional)")]
        [DataType(DataType.Time)]
        public TimeSpan? RecurringEndTime { get; set; }

        public bool IsActive { get; set; } = true;

        public static readonly string[] AllDays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
    }
}