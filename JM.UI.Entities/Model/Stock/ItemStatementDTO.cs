using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.Stock
{
    /// <summary>
    /// Comprehensive item statement (Head Office view): item metadata plus a
    /// per-size matrix of branch-wise stock movements. Mirrors the API DTO.
    /// </summary>
    public class ItemStatementDTO
    {
        public string ProductName { get; set; } = string.Empty;
        public string BaseBarcode { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
        public string BrandName { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string OriginName { get; set; } = string.Empty;
        public string CatalogueName { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SalePrice { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string PurchasedBy { get; set; } = string.Empty;

        public List<ItemStatementSizeDTO> Sizes { get; set; } = new();
        public List<ItemStatementSaleDTO> Sales { get; set; } = new();
        public List<ItemStatementBookingDTO> Bookings { get; set; } = new();
    }

    public class ItemStatementSizeDTO
    {
        public string Barcode { get; set; } = string.Empty;
        public string SizeName { get; set; } = string.Empty;
        public List<string> Branches { get; set; } = new();
        public Dictionary<string, decimal> OpeningByBranch { get; set; } = new();
        public Dictionary<string, decimal> ClosingByBranch { get; set; } = new();
        public decimal TotalOpening { get; set; }
        public decimal TotalClosing { get; set; }
        public List<ItemStatementTxnDTO> Transactions { get; set; } = new();
    }

    public class ItemStatementTxnDTO
    {
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ReferenceNo { get; set; } = string.Empty;
        public string TransactionKind { get; set; } = string.Empty;
        public int TransactionTypeID { get; set; }
        public Dictionary<string, decimal> BranchDelta { get; set; } = new();
        public decimal RunningTotal { get; set; }
    }

    public class ItemStatementSaleDTO
    {
        public DateTime Date { get; set; }
        public string InvoiceNo { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string SalesmanName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Uom { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal Discount { get; set; }
        public decimal LineAmount { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string BookingNo { get; set; } = string.Empty;
        public DateTime? BookingDate { get; set; }
    }

    public class ItemStatementBookingDTO
    {
        public DateTime Date { get; set; }
        public string BookingNo { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string SalesmanName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Uom { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal Discount { get; set; }
        public decimal LineAmount { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
