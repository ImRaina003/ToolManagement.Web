
using System.Net.Http.Json;
using ToolManagement.Web.DTOs.Inventory;
using ToolManagement.Web.Services.Interfaces;

namespace ToolManagement.Web.Services.Implementations
{
    public class InventoryService : IInventoryService
    {
        private readonly HttpClient _httpClient;

        public InventoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<InventoryResponseDto>> GetAllInventoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<InventoryResponseDto>>("api/Inventory")
                   ?? new List<InventoryResponseDto>();
        }

        public async Task<InventoryResponseDto?> GetInventoryByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<InventoryResponseDto>($"api/Inventory/{id}");
        }

        public async Task<bool> AddInventoryAsync(InventoryCreateDto inventory)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Inventory", inventory);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateInventoryAsync(int id, InventoryCreateDto inventory)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Inventory/{id}", inventory);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteInventoryAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Inventory/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}
