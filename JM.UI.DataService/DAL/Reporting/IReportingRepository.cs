using JM.UI.Entities.Model.Reporting_D;
using System;

namespace JM.UI.DataService.DAL.Reporting
{
    public interface IReportingRepository
    {
        Task<IEnumerable<ProfitLossReportDTO>> GetProfitLossReport(int? storeId, DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<BookingReportDTO>> GetBookingReport(int? storeId, DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<CustomerWiseSalesDetailDTO>> GetCustomerWiseSalesDetail(
            int? storeId,
            int? customerId,
            DateTime? fromDate,
            DateTime? toDate,
            string? searchTerm = null,
            int? groupId = null,
            int? subGroupId = null,
            int? designId = null,
            int? brandId = null,
            string? barcode = null,
            decimal? minAmount = null,
            decimal? maxAmount = null);
        Task<IEnumerable<ExchangeReportDTO>> GetExchangeReport(int? storeId, DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<GroupWiseSalesSummaryDTO>> GetGroupWiseSalesSummary(DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<GroupWiseSalesDetailsDTO>> GetGroupWiseSalesDetails(DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<InvoiceWiseSaleSummaryDTO>> GetInvoiceWiseSaleSummary(DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<PayTypeWiseSalesDetailsDTO>> GetPayTypeWiseSalesDetails(DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<PurchaseDetailDTO>> GetPurchaseDetail(DateTime? fromDate, DateTime? toDate);
        Task<IEnumerable<SalesComparisonDTO>> GetSalesComparison(
            DateTime? fromDate, DateTime? toDate, string? groupBy = "day", string? storeIds = null);
        Task<IEnumerable<SalesmanWiseDetailedDTO>> GetSalesmanWiseDetailed(
            DateTime? fromDate, DateTime? toDate, int? storeId = null, string? salesmanName = null);
        Task<IEnumerable<SalesmanWiseSummaryDTO>> GetSalesmanWiseSummary(DateTime? fromDate, DateTime? toDate);
        Task<SalesBookingReportDTO> GetSalesBookingReport(
            DateTime? fromDate,
            DateTime? toDate,
            int? storeId = null,
            int? groupId = null,
            int? subGroupId = null,
            int? designId = null,
            int? catalogueId = null,
            string? salesmanName = null,
            int? servedByUserId = null);
        Task<IEnumerable<SalesBookingUserDTO>> GetSalesBookingUsers(int? storeId = null);
        Task<SalesBookingEditResultDTO> UpdateSalesBooking(SalesBookingEditRequestDTO dto);
        Task<CollectionSummaryReportDTO> GetCollectionSummary(
            DateTime? fromDate,
            DateTime? toDate,
            int? storeId = null,
            string? sourceType = null,
            string? channel = null,
            string? search = null);
        Task<SaleAnalysisReportDTO> GetSaleAnalysis(
            DateTime? fromDate,
            DateTime? toDate,
            string? storeIds = null,
            int? groupId = null,
            int? subGroupId = null,
            int? designId = null,
            int? originId = null,
            int? colorId = null,
            int? catalogueId = null,
            string? features = null,
            string? productTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            int fastThreshold = 0,
            int slowThreshold = 0);
        Task<IEnumerable<TrialBalanceDTO>> GetTrialBalance(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode);
        Task<IEnumerable<GeneralLedgerDTO>> GetGeneralLedger(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode, int? accountId, int? voucherTypeId);
        Task<LedgerReportDTO> GetLedgerReport(string? companyCode, DateTime? fromDate, DateTime? toDate, int accountId, int? storeId);
        Task<IEnumerable<PartyBalanceDTO>> GetPartyBalance(string? companyCode, string? partyType);
        Task<IEnumerable<BalanceRollupDTO>> GetBalanceRollup(string? companyCode, int? periodId);
    }
}