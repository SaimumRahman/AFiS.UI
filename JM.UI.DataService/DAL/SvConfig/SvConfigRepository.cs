using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using JM.UI.Entities.Model.SvConfig;
using JM.UI.Entities.Services;
using Microsoft.Extensions.Logging;

namespace JM.UI.DataService.DAL.SvConfig
{
    // SV Config data access. Uses BaseRepository.GetAuthenticatedClient so the
    // circuit JWT bearer token is attached to every MainApi request.
    public class SvConfigRepository : BaseRepository, ISvConfigRepository
    {
        public SvConfigRepository(IHttpClientFactory httpClientFactory, ITokenProvider tokenProvider, ILogger<SvConfigRepository> logger)
            : base(httpClientFactory, tokenProvider, logger) { }

        public async Task<SvConfigOptionsModel?> GetOptionsAsync()
        {
            var client = GetAuthenticatedClient("MainApi");
            using var resp = await client.GetAsync("api/SvConfig/options");
            if (!resp.IsSuccessStatusCode) return null;
            var body = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null") return null;
            return System.Text.Json.JsonSerializer.Deserialize<SvConfigOptionsModel>(body,
                new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        }

        public async Task<SvConfigModel?> GetAsync(int storeId, int year, int month)
        {
            var client = GetAuthenticatedClient("MainApi");
            using var resp = await client.GetAsync($"api/SvConfig?store_id={storeId}&year={year}&month={month}");
            if (!resp.IsSuccessStatusCode) return null;
            var body = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null") return null;
            return System.Text.Json.JsonSerializer.Deserialize<SvConfigModel>(body,
                new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
        }

        public async Task<string> SaveAsync(object payload)
        {
            var client = GetAuthenticatedClient("MainApi");
            var resp = await client.PutAsJsonAsync("api/SvConfig", payload);
            if (!resp.IsSuccessStatusCode) return await resp.Content.ReadAsStringAsync();
            var body = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body)) return "Saved";
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("isSuccessStatus", out var ok) && !ok.GetBoolean())
                {
                    if (doc.RootElement.TryGetProperty("message", out var msg))
                        return msg.GetString() ?? "Save failed";
                    return "Save failed";
                }
            }
            catch { }
            return "Saved";
        }

        public async Task<List<SalesSvDailyModel>> GetSalesSvReportAsync(DateTime fromDate, DateTime toDate, int? storeId)
        {
            var client = GetAuthenticatedClient("MainApi");
            var url = $"api/SalesSv/report?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}";
            if (storeId.HasValue && storeId.Value > 0) url += $"&storeId={storeId.Value}";
            using var resp = await client.GetAsync(url);
            if (!resp.IsSuccessStatusCode) return new List<SalesSvDailyModel>();
            var body = await resp.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body) || body.Trim() == "null") return new List<SalesSvDailyModel>();
            return System.Text.Json.JsonSerializer.Deserialize<List<SalesSvDailyModel>>(body,
                new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)) ?? new List<SalesSvDailyModel>();
        }
    }
}
