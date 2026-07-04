using Inventory.Domain.Common;

namespace Inventory.Domain.Entities
{
    public class BillOfMaterials : BaseEntity
    {
        public int AssembledProductId { get; set; }
        public int RawProductId { get; set; }
        public decimal QuantityRequired { get; set; }

        // Navigation Properties
        public virtual AssembledProduct AssembledProduct { get; set; } = null!;
        public virtual Product RawProduct { get; set; } = null!;
    }
}