using Inventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class Sale:BaseEntity
    {
        [Required]
        [MaxLength(50)]
        public string SaleNumber { get; set; } = string.Empty;

        public DateTime SaleDate { get; set; }

        [MaxLength(200)]
        public string? CustomerName { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public int WarehouseId { get; set; }

        public WareHouse Warehouse { get; set; } = null!;
        public ICollection<SaleDetails> Details { get; set; } = new List<SaleDetails>();
        public ICollection<SaleReturn> Returns { get; set; } = new List<SaleReturn>();
    }

    public class SaleDetails
    {
        public int Id { get; set; }
        public int SaleId { get; set; }

        public int ProductId { get; set; }
        public int? AssembledProductId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public Sale Sale { get; set; } = null!;
        public Product? Product { get; set; }
        public AssembledProduct? AssembledProduct { get; set; }
    }
}
