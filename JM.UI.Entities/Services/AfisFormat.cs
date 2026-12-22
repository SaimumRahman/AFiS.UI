using System;

namespace JM.UI.Entities.Services
{
    /// <summary>
    /// One place for how the ERP renders dates and times.
    ///
    /// The stored value is the Bangladesh wall clock; the display is always
    /// 12-hour with AM/PM, so a user never has to convert "16:23" in their head.
    /// Date-only fields (expense date, entry date, bill date …) stay date-only.
    /// </summary>
    public static class AfisFormat
    {
        /// <summary>Date and time: 20-Dec-2026 04:23 PM.</summary>
        public const string DateTime = "dd-MMM-yyyy hh:mm tt";

        /// <summary>Date and time with seconds: 20-Dec-2026 04:23:51 PM.</summary>
        public const string DateTimeSeconds = "dd-MMM-yyyy hh:mm:ss tt";

        /// <summary>Time only: 04:23 PM.</summary>
        public const string Time = "hh:mm tt";

        /// <summary>Date only: 20-Dec-2026.</summary>
        public const string Date = "dd-MMM-yyyy";

        /// <summary>Short date and time: 20-Dec 04:23 PM.</summary>
        public const string ShortDateTime = "dd-MMM hh:mm tt";

        /// <summary>Composite format for Radzen grid columns: {0:dd-MMM-yyyy hh:mm tt}.</summary>
        public const string GridDateTime = "{0:" + DateTime + "}";

        /// <summary>Composite format for Radzen grid columns: {0:hh:mm tt}.</summary>
        public const string GridTime = "{0:" + Time + "}";

        /// <summary>Composite format for Radzen grid columns: {0:dd-MMM-yyyy}.</summary>
        public const string GridDate = "{0:" + Date + "}";

        /// <summary>Formats a nullable moment, or a dash when there is none.</summary>
        public static string OrDash(DateTime? moment, string format = DateTime)
            => moment.HasValue && moment.Value.Year > 1900 ? moment.Value.ToString(format) : "—";

        /// <summary>Formats a moment, or a dash when it is unset.</summary>
        public static string OrDash(DateTime moment, string format = DateTime)
            => moment.Year > 1900 ? moment.ToString(format) : "—";
    }
}
