namespace ToolManagement.Web.DTOs.Tools
{
    public class ToolResponseDto
    {
        public int Id { get; set; }

        public string ToolName { get; set; } = string.Empty;

        public string ToolType { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}