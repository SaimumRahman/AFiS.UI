using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using JM.UI.DataService.DAL;
using JM.UI.Entities.Model.StockAudit;
using JM.UI.Entities.Services;
using Microsoft.Extensions.Logging;

namespace JM.UI.DataService.DAL.StockAudit
{
    public class StockAuditRepository : BaseRepository, IStockAuditRepository
    {
        private readonly ILogger<StockAuditRepository> _logger;
        public StockAuditRepository(IHttpClientFactory httpClientFactory, ITokenProvider tokenProvider, ILogger<StockAuditRepository> logger)
            : base(httpClientFactory, tokenProvider, logger)
        {
            _logger = logger;
        }

        private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

        private async Task<T?> GetAsync<T>(string url)
        {
            var client = GetAuthenticatedClient("MainApi");
            using var resp = await client.GetAsync(url);
            if (!resp.IsSuccessStatusCode) return default;
            var body = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null") return default;
            return JsonSerializer.Deserialize<T>(body, _json);
        }

        private async Task<bool> PostAsync(string url, object payload)
        {
            var client = GetAuthenticatedClient("MainApi");
            using var resp = await client.PostAsJsonAsync(url, payload);
            return resp.IsSuccessStatusCode;
        }

        public async Task<List<SaAuditHeaderModel>> GetListAsync(int? storeId, string? status)
        {
            var url = "api/StockAudit/list";
            var q = new List<string>();
            if (storeId.HasValue) q.Add($"storeId={storeId.Value}");
            if (!string.IsNullOrWhiteSpace(status)) q.Add($"status={Uri.EscapeDataString(status)}");
            if (q.Count > 0) url += "?" + string.Join("&", q);
            return await GetAsync<List<SaAuditHeaderModel>>(url) ?? new List<SaAuditHeaderModel>();
        }

        public async Task<List<SaAuditHeaderModel>> GetHistoryAsync(int? storeId, int? groupId, int? productId, int? subProductId)
        {
            var url = "api/StockAudit/history";
            var q = new List<string>();
            if (storeId.HasValue) q.Add($"storeId={storeId.Value}");
            if (groupId.HasValue) q.Add($"groupId={groupId.Value}");
            if (productId.HasValue) q.Add($"productId={productId.Value}");
            if (subProductId.HasValue) q.Add($"subProductId={subProductId.Value}");
            if (q.Count > 0) url += "?" + string.Join("&", q);
            return await GetAsync<List<SaAuditHeaderModel>>(url) ?? new List<SaAuditHeaderModel>();
        }

        public async Task<SaAuditDetailModel?> GetAsync(int auditId, bool blind)
            => await GetAsync<SaAuditDetailModel>($"api/StockAudit/{auditId}?blind={blind}");

        public async Task<int> StartAsync(int storeId, int? groupId, int? productId, int? subProductId)
        {
            var client = GetAuthenticatedClient("MainApi");
            var payload = new { storeId, groupId, productId, subProductId };
            using var resp = await client.PostAsJsonAsync("api/StockAudit/start", payload);
            if (!resp.IsSuccessStatusCode) return 0;
            var body = await resp.Content.ReadAsStringAsync();
            return int.TryParse(body, out var id) ? id : 0;
        }

        public async Task<bool> RecordCountAsync(int auditId, int itemId, decimal qty, string flag, decimal flagQty, string? note)
            => await PostAsync("api/StockAudit/count", new { auditId, itemId, qty, flag, flagQty, otherNote = note });

        public async Task<bool> ConfirmZeroAsync(int auditId, int itemId)
            => await PostAsync("api/StockAudit/confirm-zero", new { auditId, itemId });

        public async Task<bool> SubmitAsync(int auditId)
            => await PostAsync("api/StockAudit/submit", new { auditId });

        public async Task<bool> CancelAsync(int auditId)
            => await PostAsync("api/StockAudit/cancel", new { auditId });

        public async Task<bool> RecountAsync(int auditId, List<int> itemIds)
            => await PostAsync("api/StockAudit/recount", new { auditId, itemIds });

        public async Task<bool> ManagerAcceptAsync(int auditId)
            => await PostAsync("api/StockAudit/manager-accept", new { auditId });

        public async Task<bool> DirectorAcceptAsync(int auditId)
            => await PostAsync("api/StockAudit/director-accept", new { auditId });

        public async Task<bool> RejectAsync(int auditId, string reason)
            => await PostAsync("api/StockAudit/reject", new { auditId, reason });

        public async Task<List<SaAuditLogModel>> GetLogAsync(int auditId)
            => await GetAsync<List<SaAuditLogModel>>($"api/StockAudit/{auditId}/log") ?? new List<SaAuditLogModel>();

        public async Task<SaVoucherModel?> GetVoucherAsync(int auditId)
            => await GetAsync<SaVoucherModel>($"api/StockAudit/{auditId}/voucher");
    }
}
