
namespace Inventory.Application.DTOs
{
    public class PurchaseResponseDto
    {
        public int Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string? SupplierName { get; set; }
        public string? Notes { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public List<PurchaseItemResponseDto> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class PurchaseItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}