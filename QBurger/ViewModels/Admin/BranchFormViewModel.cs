using System.ComponentModel.DataAnnotations;

namespace QBurger.ViewModels.Admin
{
    public class BranchFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        [Phone]
        [Display(Name = "WhatsApp Number")]
        public string? WhatsAppNumber { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [Display(Name = "Opening Hours")]
        [MaxLength(500)]
        public string? OpeningHours { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Accepts Delivery")]
        public bool AcceptsDelivery { get; set; } = true;

        [Display(Name = "Accepts Pickup")]
        public bool AcceptsPickup { get; set; } = true;
    }
}