namespace Inventory.Domain.Entities
{
    public class AssemblyDetail
    {
        public int Id { get; set; }
        public int AssemblyId { get; set; }
        public int ComponentProductId { get; set; }
        public decimal QuantityUsed { get; set; }

        // Navigation Properties
        public virtual Assembly Assembly { get; set; } = null!;
        public virtual Product ComponentProduct { get; set; } = null!;
    }
}