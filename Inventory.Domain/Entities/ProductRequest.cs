using Inventory.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventory.Domain.Enums;

namespace Inventory.Domain.Entities
{
    public class ProductRequest : BaseEntity
    {
        public int RequestedByUserId { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;  // ✅ لازم يكون موجود
        public int WarehouseId { get; set; }
        public string? Notes { get; set; }

        // Navigation Properties
        public ApplicationUser RequestedBy { get; set; } = null!;
        public WareHouse Warehouse { get; set; } = null!;
        public ICollection<ProductRequestDetail> Details { get; set; } = new List<ProductRequestDetail>();
    }

    public class ProductRequestDetail
    {
        public int Id { get; set; }
        public int ProductRequestId { get; set; }

        public int? ProductId { get; set; }
        public int? AssembledProductId { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal QuantityRequested { get; set; }

        public ProductRequest ProductRequest { get; set; } = null!;
        public Product? Product { get; set; }
        public AssembledProduct? AssembledProduct { get; set; }
    }
}
