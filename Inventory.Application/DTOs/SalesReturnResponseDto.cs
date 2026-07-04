namespace Inventory.Application.DTOs
{
    public class SalesReturnResponseDto
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public string SaleNumber { get; set; } = string.Empty;
        public DateTime ReturnDate { get; set; }
        public string? Reason { get; set; }
        public List<SalesReturnItemResponseDto> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class SalesReturnItemResponseDto
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
    }
}