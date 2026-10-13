using System.ComponentModel.DataAnnotations;

namespace QBurger.ViewModels.Admin
{
    public class PromoCodeFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(30)]
        [Display(Name = "Code")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Discount Type")]
        public bool IsPercentage { get; set; } = true;

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Value must be greater than 0")]
        [Display(Name = "Discount Value (% or EGP depending on type above)")]
        public decimal Value { get; set; }

        [Display(Name = "Minimum Order Amount (optional)")]
        [Range(0, 100000)]
        public decimal? MinOrderAmount { get; set; }

        [Display(Name = "Max Discount Cap (optional, for % discounts)")]
        [Range(0, 100000)]
        public decimal? MaxDiscountAmount { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

        [DataType(DataType.Date)]
        [Display(Name = "End Date (optional)")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "Usage Limit (optional, total redemptions)")]
        [Range(1, 100000)]
        public int? UsageLimit { get; set; }

        public bool IsActive { get; set; } = true;
    }
}