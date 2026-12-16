namespace JM.UI.Entities.Model.SalesPOS
{
    public class PaymentResultDTO
    {
        public List<PaymentTransactionDTO> Payments { get; set; } = new();
        public bool IsBookingPayment { get; set; }
        public bool IsDelivered { get; set; }

        /// <summary>Cash handed over by the customer (may exceed the amount applied).</summary>
        public decimal CashTendered { get; set; }

        /// <summary>Cash returned to the customer: tendered minus the amount applied.</summary>
        public decimal BalanceReturned { get; set; }
    }
}
