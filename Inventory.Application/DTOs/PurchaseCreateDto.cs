
using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs
{
    public class PurchaseCreateDto
    {
        [Required]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [MaxLength(200)]
        public string? SupplierName { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class PurchaseItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}