using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class PromoCode
    {
        public int Id { get; set; }

        [Required, MaxLength(30)]
        public string Code { get; set; } = string.Empty;

        public bool IsPercentage { get; set; } = true;

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal Value { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MinOrderAmount { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }

        public int? UsageLimit { get; set; }

        // [ConcurrencyCheck] makes the UPDATE carry "WHERE TimesUsed = <value we read>".
        // Without it, two checkouts redeeming the last use of a code both read the same
        // TimesUsed and both succeed, pushing usage past UsageLimit.
        // Affects only the generated WHERE clause — no schema change.
        [ConcurrencyCheck]
        public int TimesUsed { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        [NotMapped]
        public bool IsCurrentlyValid =>
            IsActive &&
            DateTime.UtcNow >= StartDate &&
            (EndDate == null || DateTime.UtcNow <= EndDate) &&
            (UsageLimit == null || TimesUsed < UsageLimit);

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}