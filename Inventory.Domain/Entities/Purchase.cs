// Purchase.cs
using Inventory.Domain.Common;

namespace Inventory.Domain.Entities
{
    public class Purchase : BaseEntity
    {
        //public int Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string? SupplierName { get; set; }
        public string? Notes { get; set; }
        public int WarehouseId { get; set; }  // ✅ موجود
        public ICollection<PurchaseDetails> Details { get; set; } = new List<PurchaseDetails>();
    }

    // PurchaseDetails.cs
    public class PurchaseDetails
    {
        public int Id { get; set; }
        public int PurchaseId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }  // ✅ موجود
        public decimal UnitPrice { get; set; }
    }
}