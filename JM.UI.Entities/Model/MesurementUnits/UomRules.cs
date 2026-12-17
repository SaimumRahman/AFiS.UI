using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.MesurementUnits
{
    /// <summary>
    /// Quantity rules derived from an item's measurement unit (UoM).
    /// <para>
    /// Which units accept a fractional quantity is configuration, not code: the
    /// <c>MesurementUnits.AllowsDecimal</c> flag is pushed in through
    /// <see cref="Configure"/> (the measurement-unit service does this whenever it
    /// loads the units). Until the flags are loaded the historical default applies
    /// (Yards / Meter only).
    /// </para>
    /// <para>
    /// Display formatting never rounds: <see cref="FormatQuantity"/> always shows
    /// exactly what is stored in the database, only trimming trailing zeros.
    /// </para>
    /// </summary>
    public static class UomRules
    {
        /// <summary>Exact display format for a stored quantity - trailing zeros trimmed, never rounded.</summary>
        public const string DisplayFormat = "0.##";

        private static readonly object Gate = new();

        /// <summary>
        /// Fallback set used until the database flags arrive: length-based units
        /// (Yards / Meter and their common spellings) allow decimals.
        /// </summary>
        private static readonly HashSet<string> FallbackDecimalUnitNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "YARD", "YARDS", "YD", "YDS",
            "METER", "METERS", "METRE", "METRES", "MTR"
        };

        private static HashSet<string> _decimalUnitNames = new(FallbackDecimalUnitNames, StringComparer.OrdinalIgnoreCase);
        private static bool _configured;

        /// <summary>True once the per-unit flags have been loaded from the database.</summary>
        public static bool IsConfigured
        {
            get { lock (Gate) return _configured; }
        }

        /// <summary>
        /// Applies the per-unit <c>AllowsDecimal</c> flags loaded from
        /// <c>MesurementUnits</c>. Names are matched case-insensitively after trimming.
        /// <para>
        /// Only length units (Meter / Yard family) can ever accept decimals: a flag set
        /// on any other unit (e.g. PCS) is ignored, because a piece can never be split.
        /// </para>
        /// </summary>
        public static void Configure(IEnumerable<(string? Name, bool AllowsDecimal)> units)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (name, allowsDecimal) in units)
            {
                if (allowsDecimal && !string.IsNullOrWhiteSpace(name) && IsLengthUnitName(name))
                    set.Add(name.Trim());
            }

            lock (Gate)
            {
                _decimalUnitNames = set;
                _configured = true;
            }
        }

        /// <summary>True for the length units (Meter / Yard family) - the only units that may accept decimals.</summary>
        public static bool IsLengthUnitName(string? uomName)
            => !string.IsNullOrWhiteSpace(uomName) && FallbackDecimalUnitNames.Contains(uomName.Trim());

        /// <summary>True when the unit allows a fractional (decimal) quantity.</summary>
        public static bool AllowsDecimalQuantity(string? uomName)
        {
            if (string.IsNullOrWhiteSpace(uomName))
                return false;

            HashSet<string> set;
            lock (Gate) set = _decimalUnitNames;
            return set.Contains(uomName.Trim());
        }

        /// <summary>
        /// Step for a quantity input: "0.01" when decimals are allowed, otherwise "1".
        /// RadzenNumeric.Step is a string (it lands on the HTML step attribute), so the
        /// value is returned already formatted.
        /// </summary>
        public static string StepFor(bool allowsDecimal)
            => allowsDecimal ? "0.01" : "1";

        /// <summary>Step for a quantity input, decided by the unit name.</summary>
        public static string StepFor(string? uomName)
            => StepFor(AllowsDecimalQuantity(uomName));

        /// <summary>
        /// Format for a quantity input. Always the exact display format: a whole-unit
        /// restriction is enforced by <see cref="Normalize"/> and <see cref="StepFor(bool)"/>,
        /// never by hiding digits (13.70 must never render as "14").
        /// </summary>
        public static string FormatFor(bool allowsDecimal)
            => DisplayFormat;

        /// <summary>Format for a quantity input, decided by the unit name.</summary>
        public static string FormatFor(string? uomName)
            => FormatFor(AllowsDecimalQuantity(uomName));

        /// <summary>
        /// Exact display of a stored quantity. Never rounds - the database value is
        /// shown as-is (e.g. 13.70 renders "13.7", 0.70 renders "0.7").
        /// </summary>
        public static string FormatQuantity(decimal quantity)
            => quantity.ToString(DisplayFormat);

        /// <summary>
        /// Rounds a quantity to a whole number when decimals are not allowed.
        /// Returns true when the value was changed.
        /// </summary>
        public static bool Normalize(bool allowsDecimal, ref decimal quantity)
        {
            if (allowsDecimal)
                return false;

            var rounded = Math.Round(quantity, 0, MidpointRounding.AwayFromZero);
            if (rounded == quantity)
                return false;

            quantity = rounded;
            return true;
        }

        /// <summary>
        /// Rounds a quantity to a whole number when the unit does not allow decimals.
        /// Returns true when the value was changed.
        /// </summary>
        public static bool Normalize(string? uomName, ref decimal quantity)
            => Normalize(AllowsDecimalQuantity(uomName), ref quantity);
    }
}
