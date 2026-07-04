using Inventory.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities
{
    public class AssembledProduct : BaseEntity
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

        public virtual ICollection<BillOfMaterials> BillOfMaterials { get; set; } = new List<BillOfMaterials>();
        public virtual ICollection<Assembly> Assemblies { get; set; } = new List<Assembly>();
        public virtual ICollection<ProductWarehouseStock> WarehouseStocks { get; set; } = new List<ProductWarehouseStock>();
    }
}
