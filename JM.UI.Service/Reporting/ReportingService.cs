using JM.UI.DataService.DAL.UnitOfWork;
using JM.UI.Entities.Model.Reporting_D;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JM.UI.Service.Reporting
{
    public class ReportingService : IReportingService
    {
        private readonly IRepositoryUnitOfWork _repositoryUnitOfWork;

        public ReportingService(IRepositoryUnitOfWork repositoryUnitOfWork)
        {
            _repositoryUnitOfWork = repositoryUnitOfWork;
        }

        public async Task<IEnumerable<ProfitLossReportDTO>> GetProfitLossReport(int? storeId, DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetProfitLossReport(storeId, fromDate, toDate);

        public async Task<IEnumerable<BookingReportDTO>> GetBookingReport(int? storeId, DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetBookingReport(storeId, fromDate, toDate);

        public async Task<IEnumerable<CustomerWiseSalesDetailDTO>> GetCustomerWiseSalesDetail(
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
            decimal? maxAmount = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetCustomerWiseSalesDetail(
                storeId, customerId, fromDate, toDate,
                searchTerm, groupId, subGroupId, designId, brandId,
                barcode, minAmount, maxAmount);

        public async Task<IEnumerable<ExchangeReportDTO>> GetExchangeReport(int? storeId, DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetExchangeReport(storeId, fromDate, toDate);

        public async Task<IEnumerable<GroupWiseSalesSummaryDTO>> GetGroupWiseSalesSummary(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetGroupWiseSalesSummary(fromDate, toDate);

        public async Task<IEnumerable<GroupWiseSalesDetailsDTO>> GetGroupWiseSalesDetails(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetGroupWiseSalesDetails(fromDate, toDate);

        public async Task<IEnumerable<InvoiceWiseSaleSummaryDTO>> GetInvoiceWiseSaleSummary(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetInvoiceWiseSaleSummary(fromDate, toDate);

        public async Task<IEnumerable<PayTypeWiseSalesDetailsDTO>> GetPayTypeWiseSalesDetails(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetPayTypeWiseSalesDetails(fromDate, toDate);

        public async Task<IEnumerable<PurchaseDetailDTO>> GetPurchaseDetail(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetPurchaseDetail(fromDate, toDate);

        public async Task<IEnumerable<SalesComparisonDTO>> GetSalesComparison(
            DateTime? fromDate, DateTime? toDate, string? groupBy = "day", string? storeIds = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetSalesComparison(
                fromDate, toDate, groupBy, storeIds);

        public async Task<IEnumerable<SalesmanWiseDetailedDTO>> GetSalesmanWiseDetailed(
            DateTime? fromDate, DateTime? toDate, int? storeId = null, string? salesmanName = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetSalesmanWiseDetailed(
                fromDate, toDate, storeId, salesmanName);

        public async Task<SalesBookingReportDTO> GetSalesBookingReport(
            DateTime? fromDate,
            DateTime? toDate,
            int? storeId = null,
            int? groupId = null,
            int? subGroupId = null,
            int? designId = null,
            int? catalogueId = null,
            string? salesmanName = null,
            int? servedByUserId = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetSalesBookingReport(
                fromDate, toDate, storeId, groupId, subGroupId, designId,
                catalogueId, salesmanName, servedByUserId);

        public async Task<IEnumerable<SalesBookingUserDTO>> GetSalesBookingUsers(int? storeId = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetSalesBookingUsers(storeId);

        public async Task<SalesBookingEditResultDTO> UpdateSalesBooking(SalesBookingEditRequestDTO dto)
            => await _repositoryUnitOfWork.ReportingRepository.UpdateSalesBooking(dto);

        public async Task<CollectionSummaryReportDTO> GetCollectionSummary(DateTime? fromDate, DateTime? toDate, int? storeId = null, string? sourceType = null, string? channel = null, string? search = null)
            => await _repositoryUnitOfWork.ReportingRepository.GetCollectionSummary(fromDate, toDate, storeId, sourceType, channel, search);
        public async Task<IEnumerable<SalesmanWiseSummaryDTO>> GetSalesmanWiseSummary(DateTime? fromDate, DateTime? toDate)
            => await _repositoryUnitOfWork.ReportingRepository.GetSalesmanWiseSummary(fromDate, toDate);

        public async Task<SaleAnalysisReportDTO> GetSaleAnalysis(
            DateTime? fromDate, DateTime? toDate,
            string? storeIds = null,
            int? groupId = null, int? subGroupId = null, int? designId = null,
            int? originId = null, int? colorId = null, int? catalogueId = null,
            string? features = null, string? productTerm = null,
            decimal? minPrice = null, decimal? maxPrice = null,
            int fastThreshold = 0, int slowThreshold = 0)
            => await _repositoryUnitOfWork.ReportingRepository.GetSaleAnalysis(
                fromDate, toDate, storeIds, groupId, subGroupId, designId,
                originId, colorId, catalogueId, features, productTerm,
                minPrice, maxPrice, fastThreshold, slowThreshold);
        public async Task<IEnumerable<TrialBalanceDTO>> GetTrialBalance(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode)
            => await _repositoryUnitOfWork.ReportingRepository.GetTrialBalance(companyCode, fromDate, toDate, branchCode);

        public async Task<IEnumerable<GeneralLedgerDTO>> GetGeneralLedger(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode, int? accountId, int? voucherTypeId)
            => await _repositoryUnitOfWork.ReportingRepository.GetGeneralLedger(companyCode, fromDate, toDate, branchCode, accountId, voucherTypeId);

        public async Task<LedgerReportDTO> GetLedgerReport(string? companyCode, DateTime? fromDate, DateTime? toDate, int accountId, int? storeId)
            => await _repositoryUnitOfWork.ReportingRepository.GetLedgerReport(companyCode, fromDate, toDate, accountId, storeId);

        public async Task<IEnumerable<PartyBalanceDTO>> GetPartyBalance(string? companyCode, string? partyType)
            => await _repositoryUnitOfWork.ReportingRepository.GetPartyBalance(companyCode, partyType);

        public async Task<IEnumerable<BalanceRollupDTO>> GetBalanceRollup(string? companyCode, int? periodId)
            => await _repositoryUnitOfWork.ReportingRepository.GetBalanceRollup(companyCode, periodId);
    }
}