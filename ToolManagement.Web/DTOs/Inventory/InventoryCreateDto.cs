namespace ToolManagement.Web.DTOs.Inventory
{
    public class InventoryCreateDto
    {
        public int ToolId { get; set; }

        public int Quantity { get; set; }

        public int MinimumStock { get; set; }
    }
}