using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleaningCompany.Domain.Models
{
    public class OrderAssignment
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; } = null!;

        [ForeignKey("Cleaner")]
        public int CleanerId { get; set; }
        public virtual Cleaner Cleaner { get; set; } = null!;

        public DateTime AssignmentDate { get; set; } = DateTime.Now;
    }
}