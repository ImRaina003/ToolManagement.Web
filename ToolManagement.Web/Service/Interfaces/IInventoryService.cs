using ToolManagement.Web.DTOs.Inventory;

namespace ToolManagement.Web.Services.Interfaces
{
    public interface IInventoryService
    {
        Task<List<InventoryResponseDto>> GetAllInventoryAsync();

        Task<InventoryResponseDto?> GetInventoryByIdAsync(int id);

        Task<bool> AddInventoryAsync(InventoryCreateDto inventory);

        Task<bool> UpdateInventoryAsync(int id, InventoryCreateDto inventory);

        Task<bool> DeleteInventoryAsync(int id);
    }
}