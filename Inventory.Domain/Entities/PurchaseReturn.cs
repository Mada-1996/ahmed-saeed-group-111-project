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
    public class PurchaseReturn : BaseEntity
    {
        public int PurchaseId { get; set; }
        public DateTime ReturnDate { get; set; }

        [MaxLength(500)]
        public string? Reason { get; set; }

        public Purchase Purchase { get; set; } = null!;
        public ICollection<PurchaseReturnDetail> Details { get; set; } = new List<PurchaseReturnDetail>();
    }

    public class PurchaseReturnDetail
    {
        public int Id { get; set; }
        public int PurchaseReturnId { get; set; }
        public int ProductId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        public PurchaseReturn PurchaseReturn { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
