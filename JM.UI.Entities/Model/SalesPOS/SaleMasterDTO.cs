using System;
using System.Collections.Generic;

namespace JM.UI.Entities.Model.SalesPOS
{
    public class SaleMasterDTO
    {
        public int SaleMasterId { get; set; }
        public string InvoiceNo { get; set; } = "";
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }
        public DateTime SalesDate { get; set; }
        public decimal SubTotal { get; set; }
        public decimal? CampaignDiscount { get; set; }
        public decimal? MembershipDiscount { get; set; }
        public decimal? InvoiceDiscount { get; set; }
        public string? InvoiceDiscountType { get; set; } = "Percentage";
        public decimal? VatAmount { get; set; }
        public decimal? VatPercentage { get; set; } = 0m;
        public decimal? ExchangeAmount { get; set; }
        public decimal? RoundingAmount { get; set; }
        public decimal NetAmount { get; set; }
        /// <summary>PIN verification / override token when this save carries a return/exchange.</summary>
        public string? ReturnVerificationToken { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? DueAmount { get; set; }
        public string? PaymentStatus { get; set; } = "Due";
        public string? SalesType { get; set; } = "Sale";
        public string? Remarks { get; set; }
        public int? SalesPersonId { get; set; }
        public string? SalesPersonName { get; set; }
        public int? ShiftId { get; set; }
        public int? StoreId { get; set; }
        public string? StoreName { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ReturnInvoiceNo { get; set; }
        public bool? IsReturnExchange { get; set; }
        public int? MembershipTypeId { get; set; }
        public string? MembershipTypeName { get; set; }
        public int? DiscountRate { get; set; }
        public int? CreatedBy { get; set; }
        /// <summary>"Served by" display name resolved by the API (core_users.UserName).</summary>
        public string? CreatedByName { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? LastModifiedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }

        // API-aligned fields
        public decimal TotalBill { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal? CashTendered { get; set; }
        public decimal? BalanceReturned { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalDue { get; set; }
        public decimal? TotalVat { get; set; }
        public bool? IsPaid { get; set; }
        public bool? IsBooking { get; set; }
        public bool? IsDraft { get; set; }
        public bool? IsDeleted { get; set; }

        // Counter day-end closing attributes (must round-trip on edit).
        public int? CounterId { get; set; }
        public DateTime? BusinessDate { get; set; }

        // Booking conversion provenance.
        public int? SourceBookingMasterId { get; set; }
        public string? BookingNo { get; set; }
        public DateTime? BookingDate { get; set; }

        public List<SaleDetailDTO> SaleDetails { get; set; } = new();
        public List<PaymentTransactionDTO> PaymentTransactions { get; set; } = new();
        public List<ReturnedItemDTO> ReturnedItems { get; set; } = new();
    }
}