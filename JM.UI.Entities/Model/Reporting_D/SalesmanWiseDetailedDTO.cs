using System;

namespace JM.UI.Entities.Model.Reporting_D
{
    public class SalesmanWiseDetailedDTO
    {
        public int SaleMasterId { get; set; }
        public string SalesmanName { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public DateTime? BookingDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public int StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Uom { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal GrossAmount { get; set; }
        /// <summary>Real discount money on this line (campaign/product or allocated invoice share).</summary>
        public decimal LineDisc { get; set; }
        /// <summary>GrossAmount - LineDisc.</summary>
        public decimal LineNet { get; set; }
        public decimal InvDisc { get; set; }
        public decimal TotalAmt { get; set; }
        public decimal ExchangeAmt { get; set; }
        public decimal NetPaid { get; set; }
        public decimal Dues { get; set; }
        public int LineId { get; set; }
    }
}
