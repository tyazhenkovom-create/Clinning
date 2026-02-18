using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleaningCompany.Domain.Models
{
    public class ServiceType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePricePerSquareMeter { get; set; }

        public int EstimatedTimePerSquareMeter { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}