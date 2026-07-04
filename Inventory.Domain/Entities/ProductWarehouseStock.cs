using Inventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class ProductWarehouseStock
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        public int? ProductId { get; set; }
        public int? AssembledProductId { get; set; }

        public WareHouse Warehouse { get; set; } = null!;
        public Product? Product { get; set; }
        public AssembledProduct? AssembledProduct { get; set; }
    }
}
