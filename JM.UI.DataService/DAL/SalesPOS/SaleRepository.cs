using JM.Infrastructure.Models;
using JM.UI.Entities.Model.SalesPOS;
using JM.UI.Entities.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace JM.UI.DataService.DAL.SalesPOS
{
    public class SaleRepository : BaseRepository, ISaleRepository
    {
        public SaleRepository(
            IHttpClientFactory httpClientFactory,
            ITokenProvider tokenProvider,
            ILogger<SaleRepository> logger)
            : base(httpClientFactory, tokenProvider, logger)
        {
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetSales()
        {
            try
            {
                _logger.LogInformation("Fetching all sales");

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync("api/SalePOS/getall");
                response.EnsureSuccessStatusCode();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during get sales");
                throw new Exception("Failed to fetch sales: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during get sales");
                throw new Exception("Unexpected error fetching sales: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetDraftSales(int? storeId = null)
        {
            try
            {
                _logger.LogInformation("Fetching draft sales for store {StoreId}", storeId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var storeParam = storeId.HasValue ? $"?storeId={storeId}" : "";
                var response = await httpClient.GetAsync($"api/SalePOS/getall-draft{storeParam}");
                response.EnsureSuccessStatusCode();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during get draft sales");
                throw new Exception("Failed to fetch draft sales: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during get draft sales");
                throw new Exception("Unexpected error fetching draft sales: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetBookingSales(int? storeId = null)
        {
            try
            {
                _logger.LogInformation("Fetching booking sales for store {StoreId}", storeId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var storeParam = storeId.HasValue ? $"?storeId={storeId}" : "";
                var response = await httpClient.GetAsync($"api/SalePOS/getall-booking{storeParam}");
                response.EnsureSuccessStatusCode();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during get booking sales");
                throw new Exception("Failed to fetch booking sales: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during get booking sales");
                throw new Exception("Unexpected error fetching booking sales: " + ex.Message, ex);
            }
        }

        public async Task<SaleMasterDTO?> GetSaleById(int id)
        {
            try
            {
                _logger.LogInformation("Fetching sale: {Id}", id);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/get/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Sale not found: {Id}", id);
                    return null;
                }

                var body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body))
                    return null;

                try
                {
                    return System.Text.Json.JsonSerializer.Deserialize<SaleMasterDTO>(body,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch
                {
                    _logger.LogWarning("Sale response was not valid JSON for id {Id}: {Body}", id, body);
                    return null;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during get sale by ID: {Id}", id);
                throw new Exception($"Failed to fetch sale: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during get sale by ID: {Id}", id);
                throw new Exception($"Unexpected error fetching sale: {ex.Message}", ex);
            }
        }

        public async Task<ResponseResult> SaveSale(SaleMasterDTO sale)
        {
            try
            {
                _logger.LogInformation("Saving sale");

                var httpClient = GetAuthenticatedClient("MainApi");
                var content = JsonContent.Create(new { Sale = sale });
                var response = await httpClient.PostAsync("api/SalePOS/insert-update", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during save sale");
                throw new Exception("Failed to save sale: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during save sale");
                throw new Exception("Unexpected error saving sale: " + ex.Message, ex);
            }
        }

        public async Task<ResponseResult> SaveDuePayment(int saleMasterId, int storeId, List<PaymentTransactionDTO> payments, int createdBy, bool isDelivered)
        {
            try
            {
                _logger.LogInformation("Saving due payment for sale: {SaleMasterId}", saleMasterId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var content = JsonContent.Create(new
                {
                    SaleMasterId = saleMasterId,
                    StoreId = storeId,
                    CreatedBy = createdBy,
                    Payments = payments,
                    IsDelivered = isDelivered
                });
                var response = await httpClient.PostAsync("api/SalePOS/save-due-payment", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during save due payment");
                throw new Exception("Failed to save due payment: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during save due payment");
                throw new Exception("Unexpected error saving due payment: " + ex.Message, ex);
            }
        }

        public async Task<ResponseResult> ProcessReturn(SalesReturnRequestDTO request)
        {
            try
            {
                _logger.LogInformation("Processing return/exchange for invoice {Invoice}", request.ReturnInvoiceNo);

                var httpClient = GetAuthenticatedClient("MainApi");
                var content = JsonContent.Create(new { Return = request });
                var response = await httpClient.PostAsync("api/SalePOS/process-return", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during return/exchange");
                throw new Exception("Failed to process return: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during return/exchange");
                throw new Exception("Unexpected error processing return: " + ex.Message, ex);
            }
        }

        public async Task<ResponseResult> CancelBooking(int saleMasterId, int storeId, int createdBy)
        {
            try
            {
                _logger.LogInformation("Cancelling booking: {SaleMasterId}", saleMasterId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var content = JsonContent.Create(new
                {
                    SaleMasterId = saleMasterId,
                    StoreId = storeId,
                    CreatedBy = createdBy
                });
                var response = await httpClient.PostAsync("api/SalePOS/cancel-booking", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during cancel booking");
                throw new Exception("Failed to cancel booking: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during cancel booking");
                throw new Exception("Unexpected error cancelling booking: " + ex.Message, ex);
            }
        }

        public async Task<ResponseResult> UnmarkDraftSale(int saleMasterId)
        {
            try
            {
                _logger.LogInformation("Unmarking draft for sale: {SaleMasterId}", saleMasterId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.PostAsync($"api/SalePOS/unmark-draft/{saleMasterId}", null);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during unmark draft");
                throw new Exception("Failed to unmark draft: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during unmark draft");
                throw new Exception("Unexpected error unmarking draft: " + ex.Message, ex);
            }
        }

        public async Task<ResponseResult> DeleteSale(int id)
        {
            try
            {
                _logger.LogInformation("Deleting sale: {Id}", id);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.DeleteAsync($"api/SalePOS/delete/{id}");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = true, Message = "Deleted successfully" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request exception during delete sale: {Id}", id);
                throw new Exception($"Failed to delete sale: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during delete sale: {Id}", id);
                throw new Exception($"Unexpected error deleting sale: {ex.Message}", ex);
            }
        }

        public async Task<ResponseResult> VoidSale(int saleMasterId, int? voidedBy)
        {
            try
            {
                _logger.LogInformation("Voiding sale: {SaleMasterId}", saleMasterId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var content = JsonContent.Create(new
                {
                    SaleMasterId = saleMasterId,
                    VoidedBy = voidedBy
                });
                var response = await httpClient.PostAsync("api/SalePOS/void", content);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during void sale: {SaleMasterId}", saleMasterId);
                throw new Exception("Failed to void sale: " + ex.Message, ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during void sale: {SaleMasterId}", saleMasterId);
                throw new Exception("Unexpected error voiding sale: " + ex.Message, ex);
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetSalesByDateRange(DateTime fromDate, DateTime toDate)
        {
            try
            {
                _logger.LogInformation("Fetching sales from {FromDate} to {ToDate}", fromDate, toDate);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/by-date-range?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("No sales found for date range");
                    return new List<SaleSummaryDTO>();
                }

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP request failed during get sales by date range");
                throw new Exception($"Failed to fetch sales by date range: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during get sales by date range");
                throw new Exception($"Unexpected error fetching sales by date range: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetSalesByCustomerId(int customerId)
        {
            try
            {
                _logger.LogInformation("Fetching sales for customer: {CustomerId}", customerId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/by-customer/{customerId}");

                if (!response.IsSuccessStatusCode)
                    return new List<SaleSummaryDTO>();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales by customer ID");
                throw;
            }
        }

        public async Task<SaleMasterDTO?> GetSaleByInvoiceNo(string invoiceNo)
        {
            try
            {
                _logger.LogInformation("Fetching sale by invoice: {InvoiceNo}", invoiceNo);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/by-invoice/{invoiceNo}");

                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<SaleMasterDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sale by invoice no");
                throw;
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> GetInvoices(DateTime date, int? storeId)
        {
            try
            {
                _logger.LogInformation("Fetching invoices for date {Date} store {StoreId}", date, storeId);

                var storeParam = storeId.HasValue ? $"&storeId={storeId}" : "";
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/by-date-and-store?date={date:yyyy-MM-dd}{storeParam}");

                if (!response.IsSuccessStatusCode)
                    return new List<SaleSummaryDTO>();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices for date range");
                throw new Exception($"Failed to fetch invoices: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<SaleSummaryDTO>> SearchInvoices(string term, int? storeId)
        {
            try
            {
                _logger.LogInformation("Searching invoices with term {Term} store {StoreId}", term, storeId);

                var storeParam = storeId.HasValue ? $"&storeId={storeId}" : "";
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/search-invoices?term={Uri.EscapeDataString(term ?? "")}{storeParam}");

                if (!response.IsSuccessStatusCode)
                    return new List<SaleSummaryDTO>();

                var sales = await response.Content.ReadFromJsonAsync<List<SaleSummaryDTO>>();
                return sales ?? new List<SaleSummaryDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching invoices");
                throw new Exception($"Failed to search invoices: {ex.Message}", ex);
            }
        }

        public async Task<string> GetNewInvoiceNo(int storeId, DateTime? saleDate = null)
        {
            try
            {
                _logger.LogInformation("Requesting new invoice number for store {StoreId} date {SaleDate}", storeId, saleDate);

                var httpClient = GetAuthenticatedClient("MainApi");
                var url = $"api/SalePOS/new-invoice-no/{storeId}";
                if (saleDate.HasValue)
                    url += $"?date={saleDate.Value:yyyy-MM-dd}";
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<InvoiceNoResponse>();
                return result?.InvoiceNo ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching new invoice number");
                throw new Exception("Failed to generate invoice number: " + ex.Message, ex);
            }
        }

        public async Task<string> GetNewExchangeInvoiceNo()
        {
            try
            {
                _logger.LogInformation("Requesting new exchange invoice number");

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync("api/SalePOS/new-exchange-invoice-no");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<InvoiceNoResponse>();
                return result?.InvoiceNo ?? string.Empty;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching new exchange invoice number");
                throw new Exception("Failed to generate exchange invoice number: " + ex.Message, ex);
            }
        }
     
        public async Task<ProductSearchDTO?> SearchByBarcode(string returnRefNo, int storeId, int? excludeDraftSaleMasterId = null)
        {
            try
            {
                _logger.LogInformation("Searching by barcode: {Barcode} in store: {StoreId}", returnRefNo, storeId);

                var httpClient = GetAuthenticatedClient("MainApi");
                // The scanned code may be a ReturnRefNo containing "/" (0102N/A011), so it
                // travels as a query parameter, never as a path segment.
                var url = $"api/SalePOS/search-barcode?returnRefNo={Uri.EscapeDataString(returnRefNo ?? string.Empty)}&storeId={storeId}";
                if (excludeDraftSaleMasterId.HasValue && excludeDraftSaleMasterId.Value > 0)
                    url += $"&excludeDraftSaleMasterId={excludeDraftSaleMasterId.Value}";
                var response = await httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<ProductSearchDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching by barcode");
                return null;
            }
        }

        public async Task<IEnumerable<ProductSearchDTO>> SearchProducts(string term, int? storeId = null, int? excludeDraftSaleMasterId = null)
        {
            try
            {
                _logger.LogInformation("Searching products: {Term}", term);

                var httpClient = GetAuthenticatedClient("MainApi");
                var url = $"api/SalePOS/search-products?term={Uri.EscapeDataString(term)}";
                if (storeId.HasValue && storeId.Value > 0)
                    url += $"&storeId={storeId.Value}";
                if (excludeDraftSaleMasterId.HasValue && excludeDraftSaleMasterId.Value > 0)
                    url += $"&excludeDraftSaleMasterId={excludeDraftSaleMasterId.Value}";
                var response = await httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<ProductSearchDTO>>();
                return result ?? new List<ProductSearchDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products");
                return new List<ProductSearchDTO>();
            }
        }

        // Group VAT (%) for an item. Returns null when the item has no group or the
        // group has no VAT configured; the POS shows null as 0.
        public async Task<decimal?> GetItemVat(int itemId)
        {
            try
            {
                _logger.LogInformation("Fetching VAT for item: {ItemId}", itemId);

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/item-vat/{itemId}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("VAT lookup failed for item {ItemId}: {Status}", itemId, response.StatusCode);
                    return null;
                }

                return await response.Content.ReadFromJsonAsync<decimal?>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching VAT for item: {ItemId}", itemId);
                return null;
            }
        }

        // ── Return/Exchange PIN ──────────────────────────────────────────────

        public async Task<ReturnPinVerificationResultDTO> VerifyReturnPin(VerifyReturnPinRequestDTO request)
        {
            const string generic = "Invoice number or PIN is incorrect.";
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.PostAsJsonAsync("api/SalePOS/verify-return-pin", request);
                if (!response.IsSuccessStatusCode)
                    return new ReturnPinVerificationResultDTO { Success = false, Message = generic };

                return await response.Content.ReadFromJsonAsync<ReturnPinVerificationResultDTO>()
                       ?? new ReturnPinVerificationResultDTO { Success = false, Message = generic };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying return PIN");
                return new ReturnPinVerificationResultDTO { Success = false, Message = generic };
            }
        }

        public async Task<ReturnPinVerificationResultDTO> ManagerOverrideReturn(ManagerOverrideRequestDTO request)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.PostAsJsonAsync("api/SalePOS/manager-override", request);
                if (!response.IsSuccessStatusCode)
                    return new ReturnPinVerificationResultDTO { Success = false, Message = "Manager override failed." };

                return await response.Content.ReadFromJsonAsync<ReturnPinVerificationResultDTO>()
                       ?? new ReturnPinVerificationResultDTO { Success = false, Message = "Manager override failed." };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting manager override");
                return new ReturnPinVerificationResultDTO { Success = false, Message = "Manager override failed." };
            }
        }

        public async Task<string?> GetReturnPin(int saleMasterId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/return-pin/{saleMasterId}");
                if (!response.IsSuccessStatusCode)
                    return null;

                var result = await response.Content.ReadFromJsonAsync<ReturnPinReprintResultDTO>();
                return result?.Pin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching the return PIN for sale {SaleMasterId}", saleMasterId);
                return null;
            }
        }

        public async Task<ReturnPinInfoDTO?> GetReturnPinInfo(int saleMasterId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"api/SalePOS/return-pin-info/{saleMasterId}");
                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<ReturnPinInfoDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching return PIN info for sale {SaleMasterId}", saleMasterId);
                return null;
            }
        }

        public async Task<ReturnPinResetResultDTO> ResetReturnPin(ResetReturnPinRequestDTO request)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.PostAsJsonAsync("api/SalePOS/reset-return-pin", request);
                if (!response.IsSuccessStatusCode)
                    return new ReturnPinResetResultDTO { Success = false, Message = "Failed to reset the PIN." };

                return await response.Content.ReadFromJsonAsync<ReturnPinResetResultDTO>()
                       ?? new ReturnPinResetResultDTO { Success = false, Message = "Failed to reset the PIN." };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting return PIN for sale {SaleMasterId}", request.SaleMasterId);
                return new ReturnPinResetResultDTO { Success = false, Message = "Failed to reset the PIN." };
            }
        }
    }

    internal class InvoiceNoResponse
    {
        public string InvoiceNo { get; set; } = string.Empty;
    }
}
