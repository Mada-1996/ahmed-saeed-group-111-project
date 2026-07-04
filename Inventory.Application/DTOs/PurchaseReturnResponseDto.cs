
namespace Inventory.Application.DTOs
{
    public class PurchaseReturnResponseDto
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; }
        public string? Reason { get; set; }
        public List<PurchaseReturnItemResponseDto> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class PurchaseReturnItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
    }
}