using Inventory.Domain.Common;
using Inventory.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities
{
    public class Product : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

        public int CategoryId { get; set; }
        public int UnitId { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; } = null!;
        public virtual Unit Unit { get; set; } = null!;

        public virtual ICollection<ProductWarehouseStock> WarehouseStocks { get; set; } = new List<ProductWarehouseStock>();
        public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

        // ✅ جديد: المواد الخام (المنتجات اللي بتستخدم في التجميع)
        public virtual ICollection<BillOfMaterials> RawMaterials { get; set; } = new List<BillOfMaterials>();

        // ✅ جديد: المنتجات اللي بتتكون من المنتج ده (لو هو منتج خام)
        public virtual ICollection<BillOfMaterials> FinishedProducts { get; set; } = new List<BillOfMaterials>();
    }
}