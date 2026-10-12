using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QBurger.ViewModels.Admin
{
    public class ProductFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        [Display(Name = "Product Name (Arabic)")]
        public string? NameAr { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(1000)]
        [Display(Name = "Description (Arabic)")]
        public string? DescriptionAr { get; set; }

        [Required]
        [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        public List<SelectListItem> CategoryOptions { get; set; } = new();

        [Display(Name = "Upload Image")]
        public IFormFile? ImageFile { get; set; }

        [Display(Name = "Or Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Best Seller")]
        public bool IsBestSeller { get; set; } = false;
    }
}