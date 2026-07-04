using System.ComponentModel.DataAnnotations;

namespace Inventory.Application.DTOs
{
    public class AssemblyCreateDto
    {
        [Required]
        public int AssembledProductId { get; set; }

        [Required]
        public int WarehouseId { get; set; }

        [Required]
        [Range(1, double.MaxValue)]
        public decimal Quantity { get; set; }

        public DateTime AssemblyDate { get; set; } = DateTime.UtcNow;
    }

    public class AssemblyResponseDto
    {
        public int Id { get; set; }
        public int AssembledProductId { get; set; }
        public string AssembledProductName { get; set; } = string.Empty;
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public DateTime AssemblyDate { get; set; }
        public List<AssemblyDetailDto> Details { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }

    public class AssemblyDetailDto
    {
        public int Id { get; set; }
        public int ComponentProductId { get; set; }
        public string ComponentProductName { get; set; } = string.Empty;
        public decimal QuantityUsed { get; set; }
    }
}
