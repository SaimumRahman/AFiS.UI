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
}
