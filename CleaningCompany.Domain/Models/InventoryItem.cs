using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleaningCompany.Domain.Models
{
    public class InventoryItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string UnitOfMeasure { get; set; } = string.Empty;

        public decimal CurrentQuantity { get; set; }

        public decimal MinQuantity { get; set; }

        [MaxLength(200)]
        public string? Supplier { get; set; }

        public virtual ICollection<InventoryTransaction> Transactions { get; set; } = new List<InventoryTransaction>();
    }
}