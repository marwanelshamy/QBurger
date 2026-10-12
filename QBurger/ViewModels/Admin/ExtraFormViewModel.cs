using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace QBurger.ViewModels.Admin
{
    public class ExtraFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "الاسم بالعربي")]
        public string? NameAr { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, 1000, ErrorMessage = "السعر لازم يكون أكبر من صفر")]
        public decimal Price { get; set; }

        [Display(Name = "رفع صورة")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "أو رابط صورة")]
        public string? ImageUrl { get; set; }

        [Display(Name = "متاحة")]
        public bool IsAvailable { get; set; } = true;
    }
}