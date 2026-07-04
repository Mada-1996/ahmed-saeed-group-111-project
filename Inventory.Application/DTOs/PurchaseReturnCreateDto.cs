
using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs
{
    public class PurchaseReturnCreateDto
    {
        [Required]
        public int PurchaseId { get; set; }

        [Required]
        public DateTime ReturnDate { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        [Required]
        public List<PurchaseReturnItemDto> Items { get; set; } = new();
    }

    public class PurchaseReturnItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public decimal Quantity { get; set; }
    }
}