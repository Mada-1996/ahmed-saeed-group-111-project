using Inventory.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inventory.Domain.Entities
{
    public class Assembly : BaseEntity
    {
        public int AssembledProductId { get; set; }
        public int WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime AssemblyDate { get; set; }

        // Navigation Properties
        public virtual AssembledProduct AssembledProduct { get; set; } = null!;
        public virtual WareHouse Warehouse { get; set; } = null!;
        public virtual ICollection<AssemblyDetail> Details { get; set; } = new List<AssemblyDetail>();
    }
}