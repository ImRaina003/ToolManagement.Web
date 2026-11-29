
using System.Net.Http.Json;
using ToolManagement.Web.DTOs.Tools;
using ToolManagement.Web.Services.Interfaces;

namespace ToolManagement.Web.Services.Implementations
{
    public class ToolService : IToolService
    {
        private readonly HttpClient _httpClient;

        public ToolService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ToolResponseDto>> GetAllToolsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ToolResponseDto>>("api/Tools")
                   ?? new List<ToolResponseDto>();
        }

        public async Task<ToolResponseDto?> GetToolByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<ToolResponseDto>($"api/Tools/{id}");
        }

        public async Task<bool> AddToolAsync(ToolDto tool)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Tools", tool);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateToolAsync(int id, ToolDto tool)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Tools/{id}", tool);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteToolAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Tools/{id}");

            return response.IsSuccessStatusCode;
        }
    }
}
