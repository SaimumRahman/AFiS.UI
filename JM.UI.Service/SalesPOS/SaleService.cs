using JM.Infrastructure.Models;
using JM.UI.DataService.DAL.UnitOfWork;
using JM.UI.Entities.Model.SalesPOS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JM.UI.Entities.Services;

namespace JM.UI.Service.SalesPOS
{
    public class SaleService : ISaleService
    {
        private readonly IRepositoryUnitOfWork _repositoryUnitOfWork;

        public SaleService(IRepositoryUnitOfWork repositoryUnitOfWork)
            => _repositoryUnitOfWork = repositoryUnitOfWork;

        public async Task<IEnumerable<SaleSummaryDTO>> GetAllSales()
        {
            return await _repositoryUnitOfWork.SaleRepository.GetSales();
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetDraftSales(int? storeId = null)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetDraftSales(storeId);
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetBookingSales(int? storeId = null)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetBookingSales(storeId);
        }

        public async Task<SaleMasterDTO?> GetSaleById(int id)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetSaleById(id);
        }

        public async Task<ResponseResult> SaveSale(SaleMasterDTO sale)
        {
            var validation = await ValidateSale(sale);
            if (!validation.IsValid)
            {
                return new ResponseResult
                {
                    IsSuccessStatus = false,
                    Message = validation.ErrorMessage
                };
            }

            // Invoice numbering is owned by the API: the number is allocated at save
            // time inside the sale transaction (and never for a held draft), so this
            // client-side prefetch only used to consume sequence numbers.
            var rawNet = CalculateNetAmount(sale);
            var paisaDiscount = Math.Round(rawNet - Math.Floor(rawNet), 2);
            sale.NetAmount = Math.Floor(rawNet);
            sale.DueAmount = sale.NetAmount - (sale.PaidAmount ?? 0);
            sale.PaymentStatus = sale.DueAmount <= 0 ? "Paid" :
                (sale.PaidAmount > 0 ? "Partial" : "Due");

            // Map to API-aligned fields
            sale.TotalBill = sale.SubTotal;
            // TotalDiscount is already set correctly by the caller (SalesPOS page)
            // using calculated amounts. Do not recalculate here.
            sale.TotalPaid = sale.PaidAmount ?? 0;
            sale.TotalDue = sale.DueAmount ?? 0;
            sale.TotalVat = sale.VatAmount;
            sale.IsPaid = sale.DueAmount <= 0;
            if (sale.IsDraft != true)
                sale.IsDraft = false;
            if (sale.IsBooking != true)
                sale.IsBooking = false;

            return await _repositoryUnitOfWork.SaleRepository.SaveSale(sale);
        }

        public async Task<ResponseResult> SaveDuePayment(int saleMasterId, int storeId, List<PaymentTransactionDTO> payments, int createdBy, bool isDelivered)
        {
            return await _repositoryUnitOfWork.SaleRepository.SaveDuePayment(saleMasterId, storeId, payments, createdBy, isDelivered);
        }

        public async Task<ResponseResult> ProcessReturn(SalesReturnRequestDTO request)
        {
            return await _repositoryUnitOfWork.SaleRepository.ProcessReturn(request);
        }

        public async Task<ResponseResult> CancelBooking(int saleMasterId, int storeId, int createdBy)
        {
            return await _repositoryUnitOfWork.SaleRepository.CancelBooking(saleMasterId, storeId, createdBy);
        }

        public async Task<ResponseResult> UnmarkDraftSale(int saleMasterId)
        {
            return await _repositoryUnitOfWork.SaleRepository.UnmarkDraftSale(saleMasterId);
        }

        public async Task<ResponseResult> DeleteSale(int id)
        {
            return await _repositoryUnitOfWork.SaleRepository.DeleteSale(id);
        }

        public async Task<ResponseResult> VoidSale(int saleMasterId, int? voidedBy)
        {
            return await _repositoryUnitOfWork.SaleRepository.VoidSale(saleMasterId, voidedBy);
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetSalesByDateRange(DateTime fromDate, DateTime toDate)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetSalesByDateRange(fromDate, toDate);
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetInvoices(DateTime date, int? storeId)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetInvoices(date, storeId);
        }

        public async Task<IEnumerable<SaleSummaryDTO>> SearchInvoices(string term, int? storeId)
        {
            return await _repositoryUnitOfWork.SaleRepository.SearchInvoices(term, storeId);
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetSalesByCustomerId(int customerId)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetSalesByCustomerId(customerId);
        }

        public async Task<SaleMasterDTO?> GetSaleByInvoiceNo(string invoiceNo)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetSaleByInvoiceNo(invoiceNo);
        }

        public async Task<string> GetNewInvoiceNo(int storeId, DateTime? saleDate = null)
        {
            return await _repositoryUnitOfWork.SaleRepository.GetNewInvoiceNo(storeId, saleDate);
        }

        public async Task<string> GetNewExchangeInvoiceNo()
        {
            return await _repositoryUnitOfWork.SaleRepository.GetNewExchangeInvoiceNo();
        }


        public async Task<ProductSearchDTO?> SearchByBarcode(string returnRefNo, int? storeId, int? excludeDraftSaleMasterId = null)
        {
            if (string.IsNullOrWhiteSpace(returnRefNo))
                throw new ArgumentException("Barcode/reference number must be provided.", nameof(returnRefNo));

            if (!storeId.HasValue || storeId.Value <= 0)
                throw new ArgumentException("A valid store is required to search a barcode.", nameof(storeId));

            return await _repositoryUnitOfWork.SaleRepository.SearchByBarcode(returnRefNo, storeId.Value, excludeDraftSaleMasterId);
        }

        public async Task<IEnumerable<ProductSearchDTO>> SearchProducts(string term, int? storeId = null, int? excludeDraftSaleMasterId = null)
        {
            return await _repositoryUnitOfWork.SaleRepository.SearchProducts(term, storeId, excludeDraftSaleMasterId);
        }

        public async Task<decimal?> GetItemVat(int itemId)
        {
            if (itemId <= 0)
                return null;

            return await _repositoryUnitOfWork.SaleRepository.GetItemVat(itemId);
        }

        public Task<(bool IsValid, string ErrorMessage)> ValidateSale(SaleMasterDTO sale)
        {
            if (sale.SaleDetails == null || sale.SaleDetails.Count == 0)
                return Task.FromResult((false, "At least one item is required."));

            if (sale.SaleDetails.Any(d => d.Qty <= 0))
                return Task.FromResult((false, "Item quantity must be greater than zero."));

            // A zero unit price is only acceptable for Consumable / Raw Material items
            // (shopping bags, pocketing, etc. that are given away with a purchase).
            // Every other item still has to carry a positive price.
            var invalidPriceLine = sale.SaleDetails
                .Where(d => (d.IsReturn ?? 0) != 1 && d.UnitPrice <= 0 && !AllowsZeroPrice(d))
                .FirstOrDefault();
            if (invalidPriceLine != null)
                return Task.FromResult((false,
                    $"Item unit price must be greater than zero ({invalidPriceLine.Barcode ?? invalidPriceLine.ProductName}). Only Consumable / Raw Material items may be sold at 0.00."));

            return Task.FromResult((true, string.Empty));
        }

        /// <summary>
        /// True when the line belongs to a Consumable / Raw Material item, which may
        /// legitimately be sold at a 0.00 price.
        /// </summary>
        private static bool AllowsZeroPrice(SaleDetailDTO detail)
        {
            if (detail.IsConsume || detail.IsRawMaterial)
                return true;

            var productType = detail.ProductType?.Trim() ?? string.Empty;
            if (productType.Equals("Consume", StringComparison.OrdinalIgnoreCase)
                || productType.Equals("Raw Material", StringComparison.OrdinalIgnoreCase)
                || productType.Equals("Both", StringComparison.OrdinalIgnoreCase))
                return true;

            var group = detail.GroupName?.Trim() ?? string.Empty;
            return group.Contains("RAW MATERIAL", StringComparison.OrdinalIgnoreCase)
                || group.Contains("CONSUM", StringComparison.OrdinalIgnoreCase);
        }

        public SaleMasterDTO CreateNew()
        {
            return new SaleMasterDTO
            {
                SalesDate = AfisClock.Now,
                CreatedDate = AfisClock.Now,
                SalesType = "Sale",
                PaymentStatus = "Due",
                VatPercentage = 0m,
                InvoiceDiscountType = "Percentage",
                IsActive = true
            };
        }

        public decimal CalculateSubTotal(List<SaleDetailDTO> details)
        {
            return details.Sum(d => d.TotalAmount);
        }

        public decimal CalculateVat(decimal subTotal, decimal vatPercentage)
        {
            return subTotal * (vatPercentage / 100m);
        }

        public decimal CalculateNetAmount(SaleMasterDTO sale)
        {
            decimal net = sale.SubTotal;

            // Discount amounts are whole taka rounded UP, exactly like the POS
            // page computes them - never a truncated fractional discount.
            if (sale.InvoiceDiscountType == "Percentage" && sale.InvoiceDiscount.HasValue)
                net -= Math.Ceiling(net * (sale.InvoiceDiscount.Value / 100m));
            else if (sale.InvoiceDiscount.HasValue)
                net -= Math.Ceiling(sale.InvoiceDiscount.Value);

            net -= Math.Ceiling(sale.CampaignDiscount ?? 0);
            net -= Math.Ceiling(sale.MembershipDiscount ?? 0);
            net -= sale.ExchangeAmount ?? 0;
            net += sale.VatAmount ?? 0;
            net += sale.RoundingAmount ?? 0;

            return Math.Max(net, 0);
        }

        // ── Return/Exchange PIN ──
        public async Task<ReturnPinVerificationResultDTO> VerifyReturnPin(VerifyReturnPinRequestDTO request)
            => await _repositoryUnitOfWork.SaleRepository.VerifyReturnPin(request);

        public async Task<ReturnPinVerificationResultDTO> ManagerOverrideReturn(ManagerOverrideRequestDTO request)
            => await _repositoryUnitOfWork.SaleRepository.ManagerOverrideReturn(request);

        public async Task<string?> GetReturnPin(int saleMasterId)
            => await _repositoryUnitOfWork.SaleRepository.GetReturnPin(saleMasterId);

        public async Task<ReturnPinInfoDTO?> GetReturnPinInfo(int saleMasterId)
            => await _repositoryUnitOfWork.SaleRepository.GetReturnPinInfo(saleMasterId);

        public async Task<ReturnPinResetResultDTO> ResetReturnPin(ResetReturnPinRequestDTO request)
            => await _repositoryUnitOfWork.SaleRepository.ResetReturnPin(request);
    }
}
