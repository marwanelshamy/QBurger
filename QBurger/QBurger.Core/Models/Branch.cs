using System.ComponentModel.DataAnnotations;

namespace QBurger.Core.Models
{
    public class Branch
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(20)]
        public string? WhatsAppNumber { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [MaxLength(500)]
        public string? OpeningHours { get; set; }

        public bool IsActive { get; set; } = true;
        public bool AcceptsDelivery { get; set; } = true;
        public bool AcceptsPickup { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<BranchProduct> BranchProducts { get; set; } = new List<BranchProduct>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}