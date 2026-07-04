
using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs
{
    public class ProductRequestCreateDto
    {
        [Required]
        public int RequestedByUserId { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Required]
        public List<ProductRequestItemDto> Items { get; set; } = new();
    }

    public class ProductRequestItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, double.MaxValue)]
        public decimal QuantityRequested { get; set; }
    }
}