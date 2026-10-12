using System.ComponentModel.DataAnnotations;

namespace QBurger.Core.Models
{
    public class Address
    {
        public int Id { get; set; }
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? ApplicationUser { get; set; }

        [Required, MaxLength(100)]
        public string Label { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string FullAddress { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Building { get; set; }

        [MaxLength(100)]
        public string? Floor { get; set; }

        [MaxLength(300)]
        public string? Landmark { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsDefault { get; set; } = false;
    }
}