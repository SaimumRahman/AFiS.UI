using System;

namespace JM.UI.Entities.Model.SalesPOS
{
    /// <summary>Invoice number + PIN entered in the Return/Exchange dialog.</summary>
    public class VerifyReturnPinRequestDTO
    {
        public string InvoiceNo { get; set; } = "";
        public string Pin { get; set; } = "";
        public int? StoreId { get; set; }
        public int? CounterId { get; set; }
        public string? Terminal { get; set; }
    }

    /// <summary>Result of a PIN verification or manager override.</summary>
    public class ReturnPinVerificationResultDTO
    {
        public bool Success { get; set; }
        public string Token { get; set; } = "";
        public string Message { get; set; } = "";
        public int SaleMasterId { get; set; }

        /// <summary>The PIN matched but its validity window has passed.</summary>
        public bool Expired { get; set; }

        /// <summary>The verified PIN was a still-valid admin reset (extends the exchange window).</summary>
        public bool AllowOutsideWindow { get; set; }
    }

    /// <summary>Manager approval for a lost slip / an invoice without a PIN.</summary>
    public class ManagerOverrideRequestDTO
    {
        public string InvoiceNo { get; set; } = "";
        public string ManagerUsername { get; set; } = "";
        public string ManagerPassword { get; set; } = "";
        public string Reason { get; set; } = "";
        public int? StoreId { get; set; }
        public int? CounterId { get; set; }
        public string? Terminal { get; set; }
    }

    /// <summary>Authorized PIN reprint payload.</summary>
    public class ReturnPinReprintResultDTO
    {
        public bool Allowed { get; set; }
        public string Pin { get; set; } = "";
    }

    /// <summary>Admin request to overwrite an invoice PIN (valid for 24 hours).</summary>
    public class ResetReturnPinRequestDTO
    {
        public int SaleMasterId { get; set; }
        public string InvoiceNo { get; set; } = "";
        public string NewPin { get; set; } = "";
        public int? StoreId { get; set; }
        public string? Terminal { get; set; }
    }

    /// <summary>PIN details shown in the Invoice Slip Preview (valid PIN only).</summary>
    public class ReturnPinInfoDTO
    {
        public bool Allowed { get; set; }
        public bool HasPin { get; set; }
        public bool IsValid { get; set; }
        public string Pin { get; set; } = "";
        public bool IsReset { get; set; }
        public int? ExchangeDay { get; set; }
        public DateTime? GeneratedAt { get; set; }
        public string GeneratedByName { get; set; } = "";
        public DateTime? ResetAt { get; set; }
        public string ResetByName { get; set; } = "";
        public DateTime? ExpiresAt { get; set; }
    }

    /// <summary>Result of an admin PIN reset.</summary>
    public class ReturnPinResetResultDTO
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public ReturnPinInfoDTO? Info { get; set; }
    }
}
