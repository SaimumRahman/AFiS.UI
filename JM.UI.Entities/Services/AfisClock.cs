using System;

namespace JM.UI.Entities.Services
{
    /// <summary>
    /// UI-side clock for business timestamps. Mirrors JM.Application.Common.Time.AfisClock:
    /// the ERP runs on Bangladesh wall-clock time (UTC+06:00, no DST) even when the
    /// hosting server is configured for UTC, so timestamps are derived from UTC.
    /// The operational day (06:00 -> 05:59:59) is a separate grouping, never a
    /// shift of the timestamp itself.
    /// </summary>
    public static class AfisClock
    {
        /// <summary>Bangladesh is UTC+06:00 all year (no daylight saving).</summary>
        public static readonly TimeSpan DhakaOffset = TimeSpan.FromHours(6);

        /// <summary>
        /// Exact current local (Bangladesh) date and time, as a wall-clock value
        /// (Kind = Unspecified). The value is already the Dhaka clock, so it must
        /// never carry a Utc kind: a Kind-aware converter or ToLocalTime would
        /// otherwise shift it a second time.
        /// </summary>
        public static DateTime Now => DateTime.SpecifyKind(DateTime.UtcNow + DhakaOffset, DateTimeKind.Unspecified);

        /// <summary>Calendar date of the local clock (rolls over at midnight).</summary>
        public static DateTime Today => Now.Date;

        /// <summary>Operational day of a local moment (same rule as dbo.fn_BusinessDate).</summary>
        public static DateTime BusinessDate(DateTime localMoment) => (localMoment - DhakaOffset).Date;

        /// <summary>Operational day that is currently running (06:00 -> 05:59:59).</summary>
        public static DateTime CurrentBusinessDate => BusinessDate(Now);

        /// <summary>
        /// Converts an instant received from the API (UTC, "Z") back to the
        /// Bangladesh wall clock the ERP stores. Unspecified/local values are
        /// returned unchanged.
        /// </summary>
        public static DateTime ToBusinessLocal(DateTime moment) => moment.Kind switch
        {
            DateTimeKind.Utc => moment + DhakaOffset,
            DateTimeKind.Local => moment.ToUniversalTime() + DhakaOffset,
            _ => moment
        };
    }
}
