using Inventory.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Inventory.Domain.Entities
{
    public class WareHouse : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Location { get; set; }

        public bool IsActive { get; set; } = true;

        // ✅ Navigation Properties
        public virtual ICollection<ProductWarehouseStock> Stocks { get; set; } = new List<ProductWarehouseStock>();
        public virtual ICollection<Assembly> Assemblies { get; set; } = new List<Assembly>();  // ✅ جديد
    }
}