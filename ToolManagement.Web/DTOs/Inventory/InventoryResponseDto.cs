namespace ToolManagement.Web.DTOs.Inventory
{
    public class InventoryResponseDto
    {
        public int Id { get; set; }

        public int ToolId { get; set; }

        public int Quantity { get; set; }

        public int MinimumStock { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}