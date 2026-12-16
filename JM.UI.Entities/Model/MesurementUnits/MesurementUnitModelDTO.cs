namespace JM.UI.Entities.Model.MesurementUnits
{
    public class MesurementUnitModelDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        /// <summary>True when a quantity in this unit may be fractional (e.g. Meter / Yards).</summary>
        public bool AllowsDecimal { get; set; }
    }
}
