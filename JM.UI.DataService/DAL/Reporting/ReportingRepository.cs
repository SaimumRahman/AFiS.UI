using JM.UI.Entities.Model.Reporting_D;
using JM.UI.Entities.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace JM.UI.DataService.DAL.Reporting
{
    public class ReportingRepository : BaseRepository, IReportingRepository
    {
        public ReportingRepository(
            IHttpClientFactory httpClientFactory,
            ITokenProvider tokenProvider,
            ILogger<ReportingRepository> logger)
            : base(httpClientFactory, tokenProvider, logger)
        {
        }

        public async Task<IEnumerable<ProfitLossReportDTO>> GetProfitLossReport(int? storeId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/Reporting/profit-loss";
                var query = new List<string>();
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<ProfitLossReportDTO>>();
                return result ?? new List<ProfitLossReportDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching profit loss report");
                throw new Exception("Failed to fetch profit loss report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<BookingReportDTO>> GetBookingReport(int? storeId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/BookingReport/booking-report";
                var query = new List<string>();
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<BookingReportDTO>>();
                return result ?? new List<BookingReportDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching booking report");
                throw new Exception("Failed to fetch booking report: " + ex.Message, ex);
            }
        }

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
        {
            try
            {
                var url = "api/CustomerWiseSalesDetail/detail";
                var query = new List<string>();
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (customerId.HasValue && customerId.Value > 0)
                    query.Add($"customerId={customerId.Value}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (!string.IsNullOrWhiteSpace(searchTerm))
                    query.Add($"searchTerm={Uri.EscapeDataString(searchTerm.Trim())}");
                if (groupId.HasValue && groupId.Value > 0)
                    query.Add($"groupId={groupId.Value}");
                if (subGroupId.HasValue && subGroupId.Value > 0)
                    query.Add($"subGroupId={subGroupId.Value}");
                if (designId.HasValue && designId.Value > 0)
                    query.Add($"designId={designId.Value}");
                if (brandId.HasValue && brandId.Value > 0)
                    query.Add($"brandId={brandId.Value}");
                if (!string.IsNullOrWhiteSpace(barcode))
                    query.Add($"barcode={Uri.EscapeDataString(barcode.Trim())}");
                if (minAmount.HasValue && minAmount.Value > 0)
                    query.Add($"minAmount={minAmount.Value}");
                if (maxAmount.HasValue && maxAmount.Value > 0)
                    query.Add($"maxAmount={maxAmount.Value}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<CustomerWiseSalesDetailDTO>>();
                return result ?? new List<CustomerWiseSalesDetailDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching customer-wise sales detail report");
                throw new Exception("Failed to fetch customer-wise sales detail report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<ExchangeReportDTO>> GetExchangeReport(int? storeId, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/ExchangeReport/detail";
                var query = new List<string>();
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<ExchangeReportDTO>>();
                return result ?? new List<ExchangeReportDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching exchange report");
                throw new Exception("Failed to fetch exchange report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<GroupWiseSalesSummaryDTO>> GetGroupWiseSalesSummary(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/GroupWiseSalesSummary/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<GroupWiseSalesSummaryDTO>>();
                return result ?? new List<GroupWiseSalesSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching group-wise sales summary report");
                throw new Exception("Failed to fetch group-wise sales summary report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<GroupWiseSalesDetailsDTO>> GetGroupWiseSalesDetails(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/GroupWiseSalesDetails/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<GroupWiseSalesDetailsDTO>>();
                return result ?? new List<GroupWiseSalesDetailsDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching group-wise sales details report");
                throw new Exception("Failed to fetch group-wise sales details report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<InvoiceWiseSaleSummaryDTO>> GetInvoiceWiseSaleSummary(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/InvoiceWiseSaleSummary/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<InvoiceWiseSaleSummaryDTO>>();
                return result ?? new List<InvoiceWiseSaleSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice-wise sale summary report");
                throw new Exception("Failed to fetch invoice-wise sale summary report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<PayTypeWiseSalesDetailsDTO>> GetPayTypeWiseSalesDetails(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/PayTypeWiseSalesDetails/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<PayTypeWiseSalesDetailsDTO>>();
                return result ?? new List<PayTypeWiseSalesDetailsDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching pay type-wise sales details report");
                throw new Exception("Failed to fetch pay type-wise sales details report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<PurchaseDetailDTO>> GetPurchaseDetail(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/PurchaseDetail/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<PurchaseDetailDTO>>();
                return result ?? new List<PurchaseDetailDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching purchase detail report");
                throw new Exception("Failed to fetch purchase detail report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SalesComparisonDTO>> GetSalesComparison(
            DateTime? fromDate, DateTime? toDate, string? groupBy = "day", string? storeIds = null)
        {
            try
            {
                var url = "api/SalesComparison/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (!string.IsNullOrWhiteSpace(groupBy))
                    query.Add($"groupBy={Uri.EscapeDataString(groupBy)}");
                if (!string.IsNullOrWhiteSpace(storeIds))
                    query.Add($"storeIds={Uri.EscapeDataString(storeIds)}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<SalesComparisonDTO>>();
                return result ?? new List<SalesComparisonDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales comparison report");
                throw new Exception("Failed to fetch sales comparison report: " + ex.Message, ex);
            }
        }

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
        {
            try
            {
                var url = "api/SalesBooking/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (groupId.HasValue && groupId.Value > 0)
                    query.Add($"groupId={groupId.Value}");
                if (subGroupId.HasValue && subGroupId.Value > 0)
                    query.Add($"subGroupId={subGroupId.Value}");
                if (designId.HasValue && designId.Value > 0)
                    query.Add($"designId={designId.Value}");
                if (catalogueId.HasValue && catalogueId.Value > 0)
                    query.Add($"catalogueId={catalogueId.Value}");
                if (!string.IsNullOrWhiteSpace(salesmanName))
                    query.Add($"salesmanName={Uri.EscapeDataString(salesmanName)}");
                if (servedByUserId.HasValue && servedByUserId.Value > 0)
                    query.Add($"servedByUserId={servedByUserId.Value}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<SalesBookingReportDTO>();
                return result ?? new SalesBookingReportDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales & booking report");
                throw new Exception("Failed to fetch sales & booking report: " + ex.Message, ex);
            }
        }

        public async Task<CollectionSummaryReportDTO> GetCollectionSummary(DateTime? fromDate, DateTime? toDate, int? storeId = null, string? sourceType = null, string? channel = null, string? search = null)
        {
            try
            {
                var url = "api/CollectionSummary/detail";
                var query = new List<string>();
                if (fromDate.HasValue) query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue) query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (storeId.HasValue && storeId.Value > 0) query.Add($"storeId={storeId.Value}");
                if (!string.IsNullOrWhiteSpace(sourceType) && sourceType != "ALL") query.Add($"sourceType={Uri.EscapeDataString(sourceType)}");
                if (!string.IsNullOrWhiteSpace(channel) && channel != "ALL") query.Add($"channel={Uri.EscapeDataString(channel)}");
                if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
                if (query.Any()) url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<CollectionSummaryReportDTO>();
                return result ?? new CollectionSummaryReportDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching collection summary report");
                throw new Exception("Failed to fetch collection summary report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SalesBookingUserDTO>> GetSalesBookingUsers(int? storeId = null)
        {
            try
            {
                var url = "api/SalesBooking/users";
                if (storeId.HasValue && storeId.Value > 0)
                    url += $"?storeId={storeId.Value}";

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<SalesBookingUserDTO>>();
                return result ?? new List<SalesBookingUserDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales & booking report users");
                throw new Exception("Failed to fetch served-by users: " + ex.Message, ex);
            }
        }
        public async Task<SalesBookingEditResultDTO> UpdateSalesBooking(SalesBookingEditRequestDTO dto)
        {
            try
            {
                var client = GetAuthenticatedClient("MainApi");
                var response = await client.PostAsJsonAsync("api/SalesBooking/update", dto);
                if (!response.IsSuccessStatusCode)
                {
                    var err = await response.Content.ReadAsStringAsync();
                    return new SalesBookingEditResultDTO { Success = false, Message = string.IsNullOrWhiteSpace(err) ? (response.ReasonPhrase ?? "Request failed") : err };
                }
                var result = await response.Content.ReadFromJsonAsync<SalesBookingEditResultDTO>();
                return result ?? new SalesBookingEditResultDTO { Success = true, Message = "Updated." };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sales/booking from report");
                return new SalesBookingEditResultDTO { Success = false, Message = ex.Message };
            }
        }


        public async Task<IEnumerable<SalesmanWiseDetailedDTO>> GetSalesmanWiseDetailed(
            DateTime? fromDate, DateTime? toDate, int? storeId = null, string? salesmanName = null)
        {
            try
            {
                var url = "api/SalesmanWiseDetailed/detail";                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (!string.IsNullOrWhiteSpace(salesmanName))
                    query.Add($"salesmanName={Uri.EscapeDataString(salesmanName)}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<SalesmanWiseDetailedDTO>>();
                return result ?? new List<SalesmanWiseDetailedDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching salesman-wise detailed report");
                throw new Exception("Failed to fetch salesman-wise detailed report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SalesmanWiseSummaryDTO>> GetSalesmanWiseSummary(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var url = "api/SalesmanWiseSummary/detail";
                var query = new List<string>();
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<SalesmanWiseSummaryDTO>>();
                return result ?? new List<SalesmanWiseSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching salesman-wise summary report");
                throw new Exception("Failed to fetch salesman-wise summary report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<TrialBalanceDTO>> GetTrialBalance(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode)
        {
            try
            {
                var url = "api/AccountingReport/trial-balance";
                var query = new List<string>();
                if (!string.IsNullOrWhiteSpace(companyCode))
                    query.Add($"companyCode={Uri.EscapeDataString(companyCode)}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (!string.IsNullOrWhiteSpace(branchCode))
                    query.Add($"branchCode={Uri.EscapeDataString(branchCode)}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<TrialBalanceDTO>>();
                return result ?? new List<TrialBalanceDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching trial balance report");
                throw new Exception("Failed to fetch trial balance report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<GeneralLedgerDTO>> GetGeneralLedger(string? companyCode, DateTime? fromDate, DateTime? toDate, string? branchCode, int? accountId, int? voucherTypeId)
        {
            try
            {
                var url = "api/AccountingReport/general-ledger";
                var query = new List<string>();
                if (!string.IsNullOrWhiteSpace(companyCode))
                    query.Add($"companyCode={Uri.EscapeDataString(companyCode)}");
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (!string.IsNullOrWhiteSpace(branchCode))
                    query.Add($"branchCode={Uri.EscapeDataString(branchCode)}");
                if (accountId.HasValue && accountId.Value > 0)
                    query.Add($"accountId={accountId.Value}");
                if (voucherTypeId.HasValue && voucherTypeId.Value > 0)
                    query.Add($"voucherTypeId={voucherTypeId.Value}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<GeneralLedgerDTO>>();
                return result ?? new List<GeneralLedgerDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching general ledger report");
                throw new Exception("Failed to fetch general ledger report: " + ex.Message, ex);
            }
        }

        public async Task<LedgerReportDTO> GetLedgerReport(string? companyCode, DateTime? fromDate, DateTime? toDate, int accountId, int? storeId)
        {
            try
            {
                var url = "api/LedgerReport/detail";
                var query = new List<string> { $"accountId={accountId}" };
                if (fromDate.HasValue)
                    query.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue)
                    query.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (storeId.HasValue && storeId.Value > 0)
                    query.Add($"storeId={storeId.Value}");
                if (!string.IsNullOrWhiteSpace(companyCode))
                    query.Add($"companyCode={Uri.EscapeDataString(companyCode)}");
                url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<LedgerReportDTO>();
                return result ?? new LedgerReportDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching ledger report");
                throw new Exception("Failed to fetch ledger report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<PartyBalanceDTO>> GetPartyBalance(string? companyCode, string? partyType)
        {
            try
            {
                var url = "api/AccountingReport/party-balance";
                var query = new List<string>();
                if (!string.IsNullOrWhiteSpace(companyCode))
                    query.Add($"companyCode={Uri.EscapeDataString(companyCode)}");
                if (!string.IsNullOrWhiteSpace(partyType))
                    query.Add($"partyType={Uri.EscapeDataString(partyType)}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<PartyBalanceDTO>>();
                return result ?? new List<PartyBalanceDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching party balance report");
                throw new Exception("Failed to fetch party balance report: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<BalanceRollupDTO>> GetBalanceRollup(string? companyCode, int? periodId)
        {
            try
            {
                var url = "api/AccountingReport/balance-rollup";
                var query = new List<string>();
                if (!string.IsNullOrWhiteSpace(companyCode))
                    query.Add($"companyCode={Uri.EscapeDataString(companyCode)}");
                if (periodId.HasValue && periodId.Value > 0)
                    query.Add($"periodId={periodId.Value}");
                if (query.Any())
                    url += "?" + string.Join("&", query);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<BalanceRollupDTO>>();
                return result ?? new List<BalanceRollupDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching balance rollup report");
                throw new Exception("Failed to fetch balance rollup report: " + ex.Message, ex);
            }
        }

        public async Task<SaleAnalysisReportDTO> GetSaleAnalysis(
            DateTime? fromDate, DateTime? toDate,
            string? storeIds = null,
            int? groupId = null, int? subGroupId = null, int? designId = null,
            int? originId = null, int? colorId = null, int? catalogueId = null,
            string? features = null, string? productTerm = null,
            decimal? minPrice = null, decimal? maxPrice = null,
            int fastThreshold = 0, int slowThreshold = 0)
        {
            try
            {
                var url = "api/SaleAnalysis/detail";
                var q = new List<string>();
                if (fromDate.HasValue) q.Add($"fromDate={fromDate.Value:yyyy-MM-dd}");
                if (toDate.HasValue) q.Add($"toDate={toDate.Value:yyyy-MM-dd}");
                if (!string.IsNullOrWhiteSpace(storeIds)) q.Add($"storeIds={Uri.EscapeDataString(storeIds)}");
                if (groupId.HasValue) q.Add($"groupId={groupId.Value}");
                if (subGroupId.HasValue) q.Add($"subGroupId={subGroupId.Value}");
                if (designId.HasValue) q.Add($"designId={designId.Value}");
                if (originId.HasValue) q.Add($"originId={originId.Value}");
                if (colorId.HasValue) q.Add($"colorId={colorId.Value}");
                if (catalogueId.HasValue) q.Add($"catalogueId={catalogueId.Value}");
                if (!string.IsNullOrWhiteSpace(features)) q.Add($"features={Uri.EscapeDataString(features)}");
                if (!string.IsNullOrWhiteSpace(productTerm)) q.Add($"productTerm={Uri.EscapeDataString(productTerm)}");
                if (minPrice.HasValue) q.Add($"minPrice={minPrice.Value}");
                if (maxPrice.HasValue) q.Add($"maxPrice={maxPrice.Value}");
                q.Add($"fastThreshold={fastThreshold}");
                q.Add($"slowThreshold={slowThreshold}");
                if (q.Any()) url += "?" + string.Join("&", q);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<SaleAnalysisReportDTO>();
                return result ?? new SaleAnalysisReportDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sale analysis report");
                throw new Exception("Failed to fetch sale analysis report: " + ex.Message, ex);
            }
        }
    }
}