using JM.Infrastructure.Models;
using JM.UI.Entities.Model.SalesPOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JM.UI.DataService.DAL.SalesPOS
{
    public interface ISaleRepository
    {
        Task<IEnumerable<SaleSummaryDTO>> GetSales();
        Task<IEnumerable<SaleSummaryDTO>> GetDraftSales(int? storeId = null);
        Task<IEnumerable<SaleSummaryDTO>> GetBookingSales(int? storeId = null);
        Task<SaleMasterDTO?> GetSaleById(int id);
        Task<ResponseResult> SaveSale(SaleMasterDTO sale);
        Task<ResponseResult> SaveDuePayment(int saleMasterId, int storeId, List<PaymentTransactionDTO> payments, int createdBy, bool isDelivered);
        Task<ResponseResult> ProcessReturn(SalesReturnRequestDTO request);
        Task<ResponseResult> CancelBooking(int saleMasterId, int storeId, int createdBy);
        Task<ResponseResult> UnmarkDraftSale(int saleMasterId);
        Task<ResponseResult> DeleteSale(int id);
        Task<ResponseResult> VoidSale(int saleMasterId, int? voidedBy);
        Task<IEnumerable<SaleSummaryDTO>> GetSalesByDateRange(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<SaleSummaryDTO>> GetInvoices(DateTime date, int? storeId);
        Task<IEnumerable<SaleSummaryDTO>> SearchInvoices(string term, int? storeId);
        Task<IEnumerable<SaleSummaryDTO>> GetSalesByCustomerId(int customerId);
        Task<SaleMasterDTO?> GetSaleByInvoiceNo(string invoiceNo);
        Task<string> GetNewInvoiceNo(int storeId, DateTime? saleDate = null);
        Task<string> GetNewExchangeInvoiceNo();
        Task<ProductSearchDTO?> SearchByBarcode(string returnRefNo, int storeId, int? excludeDraftSaleMasterId = null);
        Task<IEnumerable<ProductSearchDTO>> SearchProducts(string term, int? storeId = null, int? excludeDraftSaleMasterId = null);

        /// <summary>VAT (%) configured on the item's group; null when no group/VAT is set.</summary>
        Task<decimal?> GetItemVat(int itemId);

        // ── Return/Exchange PIN ──────────────────────────────────────────
        /// <summary>Verifies invoice number + PIN on the server; returns a short-lived token.</summary>
        Task<ReturnPinVerificationResultDTO> VerifyReturnPin(VerifyReturnPinRequestDTO request);

        /// <summary>Manager approval for a lost slip / an invoice without a PIN.</summary>
        Task<ReturnPinVerificationResultDTO> ManagerOverrideReturn(ManagerOverrideRequestDTO request);

        /// <summary>Authorized PIN reprint (null when not permitted or no PIN).</summary>
        Task<string?> GetReturnPin(int saleMasterId);

        /// <summary>PIN details for the Invoice Slip Preview (RESET_PIN permission).</summary>
        Task<ReturnPinInfoDTO?> GetReturnPinInfo(int saleMasterId);

        /// <summary>Overwrites the PIN with a new 6-digit value valid for 24 hours.</summary>
        Task<ReturnPinResetResultDTO> ResetReturnPin(ResetReturnPinRequestDTO request);
    }
}
