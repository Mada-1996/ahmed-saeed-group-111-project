using Inventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Domain.Entities
{
    public class SaleReturn : BaseEntity
    {
        public int SaleId { get; set; }
        public DateTime ReturnDate { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public Sale Sale { get; set; } = null!;
        public ICollection<SaleReturnDetail> Details { get; set; } = new List<SaleReturnDetail>();
    }

    public class SaleReturnDetail
    {
        public int Id { get; set; }
        public int SaleReturnId { get; set; }

        public int ProductId { get; set; }
        public int? AssembledProductId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        public SaleReturn SaleReturn { get; set; } = null!;
        public Product? Product { get; set; }
        public AssembledProduct? AssembledProduct { get; set; }
    }
}
