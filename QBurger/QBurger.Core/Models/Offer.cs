using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QBurger.Core.Models
{
    public class Offer
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required, Column(TypeName = "decimal(10,2)")]
        public decimal DiscountedPrice { get; set; }

        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }

        [MaxLength(20)]
        public string? RecurringDays { get; set; }
        public TimeSpan? RecurringStartTime { get; set; }
        public TimeSpan? RecurringEndTime { get; set; }

        public bool IsActive { get; set; } = true;

        [NotMapped]
        public bool IsCurrentlyValid
        {
            get
            {
                if (!IsActive) return false;

                var utcNow = DateTime.UtcNow;
                if (utcNow < StartDate) return false;
                if (EndDate.HasValue && utcNow > EndDate.Value) return false;

                // No recurring window configured = valid any time within the date range above.
                if (string.IsNullOrEmpty(RecurringDays) && RecurringStartTime == null && RecurringEndTime == null)
                    return true;

                // Recurring day/time checks use server LOCAL time (not UTC) since "Friday 6-11 PM"
                // only makes sense in the restaurant's own timezone, not UTC.
                var now = DateTime.Now;

                if (!string.IsNullOrEmpty(RecurringDays))
                {
                    var today = now.ToString("ddd", System.Globalization.CultureInfo.InvariantCulture); // "Mon", "Tue"...
                    var days = RecurringDays.Split(',', StringSplitOptions.TrimEntries);
                    if (!days.Contains(today))
                        return false;
                }

                if (RecurringStartTime.HasValue && RecurringEndTime.HasValue)
                {
                    var currentTime = now.TimeOfDay;

                    if (RecurringStartTime <= RecurringEndTime)
                    {
                        // same-day window, e.g. 18:00 - 23:00
                        if (currentTime < RecurringStartTime.Value || currentTime > RecurringEndTime.Value)
                            return false;
                    }
                    else
                    {
                        // overnight window, e.g. 22:00 - 02:00
                        if (currentTime < RecurringStartTime.Value && currentTime > RecurringEndTime.Value)
                            return false;
                    }
                }

                return true;
            }
        }
    }
}