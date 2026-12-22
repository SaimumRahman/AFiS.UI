using JM.Infrastructure.Models;
using JM.UI.Entities.Model.Items;
using JM.UI.Entities.Model.PurchaseItems;
using JM.UI.Entities.Model.SubGroups;
using JM.UI.Entities.Services;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace JM.UI.DataService.DAL.Items
{
    public class ItemRepository : BaseRepository, IItemRepository
    {
        public ItemRepository(
            IHttpClientFactory httpClientFactory,
            ITokenProvider tokenProvider,
            ILogger<ItemRepository> logger)
            : base(httpClientFactory, tokenProvider, logger)
        {
        }

        public async Task<IEnumerable<ItemDTO>> GetItems()
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync("Items/GetAllItems");
                response.EnsureSuccessStatusCode();

                var items = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return items ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all items");
                throw;
            }
        }
        public async Task<IEnumerable<ItemDTO>> GetItemByPurchaseId(int purchaseId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemByPurchaseId?purchaseId={purchaseId}");
                response.EnsureSuccessStatusCode();

                var items = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return items ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all items");
                throw;
            }
        }
        public async Task<IEnumerable<ItemDTO>> GetItemsByStoreId(int storeId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemsByStoreId/{storeId}");
                response.EnsureSuccessStatusCode();

                var items = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return items ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items for store: {StoreId}", storeId);
                throw;
            }
        }

        public async Task<ItemDTO?> GetItemById(int id)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemById/{id}");

                if (!response.IsSuccessStatusCode)
                    return null;

                return await response.Content.ReadFromJsonAsync<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching item by ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ItemDTO>> GetItemsByDesignColor(int designId, int colorId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemsByDesignColor?designId={designId}&colorId={colorId}");
                response.EnsureSuccessStatusCode();
                var items = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return items ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items by design/color: {DesignId}/{ColorId}", designId, colorId);
                throw;
            }
        }

        public async Task<IEnumerable<ItemDTO>> GetItemsByBaseBarcode(string baseBarcode)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemsByBaseBarcode?baseBarcode={Uri.EscapeDataString(baseBarcode)}");
                response.EnsureSuccessStatusCode();
                var items = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return items ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items by base barcode: {BaseBarcode}", baseBarcode);
                throw;
            }
        }

        public async Task<ResponseResult> CreateItem(CreateItemRequestDTO createItemRequest)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var request = new
                {
                    CreateItemRequest = createItemRequest
                };
                var response = await httpClient.PostAsJsonAsync("Items/SaveUpdateItem", request);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving item");
                throw;
            }
        }

        public async Task<ResponseResult> UpdateItem(UpdateItemDTO item)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var request = new
                {
                    Item = new UpdateItemDTO
                    {
                        Id = item.Id,
                        Name = item.Name,
                        SalePrice = item.SalePrice,
                        MesurementUnitId = item.MesurementUnitId,
                        AlarmLevel = item.AlarmLevel,
                        LastModifiedBy = item.LastModifiedBy,
                        LastModifiedDate = item.LastModifiedDate,
                        BrandId = item.BrandId,
                        OriginId = item.OriginId,
                        Origin = item.Origin,
                        Features = item.Features,
                        ItemWiseFeatureId = item.ItemWiseFeatureId,
                        FeatureIds = item.FeatureIds,
                        FeaturesDisplay = item.FeaturesDisplay,
                        PurchasePrice = item.PurchasePrice,
                        ImageBase64 = item.ImageBase64,
                        ClearImage = item.ClearImage,
                        OldBarcode = item.OldBarcode
                    }
                };
                var response = await httpClient.PutAsJsonAsync("Items/UpdateItem", request);
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<ResponseResult>();
                return result ?? new ResponseResult { IsSuccessStatus = false, Message = "No response from server" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item");
                throw;
            }
        }

        public async Task<ResponseResult> DeleteItem(int id)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.DeleteAsync($"Items/DeleteItem/{id}");
                response.EnsureSuccessStatusCode();

                // Read and deserialize the response content
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<ResponseResult>(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item: {Id}", id);
                throw;
            }
        }
        public async Task<IEnumerable<ItemDTO>> LoadItemsBySubGroup(int subGroupId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemsBySubGroupId/{subGroupId}");

                if (!response.IsSuccessStatusCode)
                    return null;

                var subGroups = await response.Content.ReadFromJsonAsync<List<ItemDTO>>();
                return subGroups ?? new List<ItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sub-group by ID: {Id}", subGroupId);
                throw;
            }
        }

        public async Task<IEnumerable<PurchaseItemDTO>> GetItemByGroupIdWithStock(int groupId)
        {
            try
            {
                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync($"Items/GetItemByGroupIdWithStock?groupId={groupId}");
                response.EnsureSuccessStatusCode();

                var items = await response.Content.ReadFromJsonAsync<List<PurchaseItemDTO>>();
                return items ?? new List<PurchaseItemDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching items by group ID with stock: {GroupId}", groupId);
                throw;
            }
        }

        public async Task<IEnumerable<TransactionTypeDTO>> GetTransactionTypes()
        {
            try
            {
                _logger.LogInformation("Fetching transaction types");

                var httpClient = GetAuthenticatedClient("MainApi");
                var response = await httpClient.GetAsync("Items/GetTransactionTypes");
                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<List<TransactionTypeDTO>>();
                return result ?? new List<TransactionTypeDTO>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching transaction types");
                throw;
            }
        }
    }
}
