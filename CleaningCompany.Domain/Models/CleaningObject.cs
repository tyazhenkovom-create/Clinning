using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleaningCompany.Domain.Models
{
    public class CleaningObject
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ObjectType { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal SquareMeters { get; set; }

        [MaxLength(500)]
        public string? SpecialInstructions { get; set; }

        [ForeignKey("Client")]
        public int ClientId { get; set; }
        public virtual Client Client { get; set; } = null!;

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}