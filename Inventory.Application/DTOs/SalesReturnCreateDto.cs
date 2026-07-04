using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs
{
    public class SalesReturnCreateDto
    {
        [Required]
        public int SaleId { get; set; }

        [Required]
        public DateTime ReturnDate { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        [Required]
        public List<SalesReturnItemDto> Items { get; set; } = new();
    }

    public class SalesReturnItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public decimal Quantity { get; set; }
    }
}