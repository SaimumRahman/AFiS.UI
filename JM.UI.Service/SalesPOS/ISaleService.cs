using JM.Infrastructure.Models;
using JM.UI.Entities.Model.SalesPOS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JM.UI.Service.SalesPOS
{
    public interface ISaleService
    {
        Task<IEnumerable<SaleSummaryDTO>> GetAllSales();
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
        Task<ProductSearchDTO?> SearchByBarcode(string returnRefNo, int? storeId, int? excludeDraftSaleMasterId = null);
        Task<IEnumerable<ProductSearchDTO>> SearchProducts(string term, int? storeId = null, int? excludeDraftSaleMasterId = null);

        /// <summary>VAT (%) configured on the item's group; null when no group/VAT is set.</summary>
        Task<decimal?> GetItemVat(int itemId);
        Task<(bool IsValid, string ErrorMessage)> ValidateSale(SaleMasterDTO sale);
        SaleMasterDTO CreateNew();
        decimal CalculateSubTotal(List<SaleDetailDTO> details);
        decimal CalculateVat(decimal subTotal, decimal vatPercentage);
        decimal CalculateNetAmount(SaleMasterDTO sale);

        // ── Return/Exchange PIN ──
        Task<ReturnPinVerificationResultDTO> VerifyReturnPin(VerifyReturnPinRequestDTO request);
        Task<ReturnPinVerificationResultDTO> ManagerOverrideReturn(ManagerOverrideRequestDTO request);
        Task<string?> GetReturnPin(int saleMasterId);
        Task<ReturnPinInfoDTO?> GetReturnPinInfo(int saleMasterId);
        Task<ReturnPinResetResultDTO> ResetReturnPin(ResetReturnPinRequestDTO request);
    }
}
