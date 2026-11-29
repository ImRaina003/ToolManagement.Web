using ToolManagement.Web.DTOs.Tools;

namespace ToolManagement.Web.Services.Interfaces
{
    public interface IToolService
    {
        Task<List<ToolResponseDto>> GetAllToolsAsync();

        Task<ToolResponseDto?> GetToolByIdAsync(int id);

        Task<bool> AddToolAsync(ToolDto tool);

        Task<bool> UpdateToolAsync(int id, ToolDto tool);

        Task<bool> DeleteToolAsync(int id);
    }
}