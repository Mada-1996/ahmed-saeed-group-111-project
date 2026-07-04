using Inventory.Domain.Common;
using Inventory.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class StockMovement : BaseEntity
    {
        public int? ProductId { get; set; }
        public int? AssembledProductId { get; set; }
        public int WarehouseId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        public MovementType MovementType { get; set; }

        [Required]
        [MaxLength(200)]
        public string ActionName { get; set; } = string.Empty;

        public int? ReferenceId { get; set; }
        public DateTime MovementDate { get; set; }

        public Product? Product { get; set; }
        public AssembledProduct? AssembledProduct { get; set; }
        public WareHouse WareHouse { get; set; } = null!;
    }
}
