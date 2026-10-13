namespace QBurger.Shared.Extensions
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Marks a DateTime as UTC without shifting its value.
        /// </summary>
        /// <remarks>
        /// Npgsql maps <see cref="DateTime"/> to PostgreSQL <c>timestamp with time zone</c> and
        /// throws unless <see cref="DateTime.Kind"/> is <see cref="DateTimeKind.Utc"/>. Dates that
        /// arrive from an <c>&lt;input type="date"&gt;</c> are parsed as
        /// <see cref="DateTimeKind.Unspecified"/>, and defaults like <see cref="DateTime.Today"/>
        /// are <see cref="DateTimeKind.Local"/> — both would fail on save.
        ///
        /// These are calendar dates with no time component, so the intent is "this day", not
        /// "this instant in the server's time zone". We therefore relabel rather than convert:
        /// ToUniversalTime() would shift 2026-10-20 to 2026-10-19 for any positive UTC offset,
        /// silently moving an offer's start date a day earlier.
        /// </remarks>
        public static DateTime AsUtc(this DateTime value) =>
            DateTime.SpecifyKind(value, DateTimeKind.Utc);

        /// <inheritdoc cref="AsUtc(DateTime)"/>
        public static DateTime? AsUtc(this DateTime? value) =>
            value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : null;
    }
}
