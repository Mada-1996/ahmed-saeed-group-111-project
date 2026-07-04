using Inventory.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace Inventory.Domain.Entities
{
    public class Unit : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<AssembledProduct> AssembledProducts { get; set; } = new List<AssembledProduct>();
    }
}