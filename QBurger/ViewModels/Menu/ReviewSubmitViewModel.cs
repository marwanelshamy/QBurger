using System.ComponentModel.DataAnnotations;

namespace QBurger.ViewModels.Menu
{
    public class ReviewSubmitViewModel
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating from 1 to 5")]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }
    }
}