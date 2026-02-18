using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleaningCompany.Domain.Models
{
    public class Cleaner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PassportData { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Qualification { get; set; } = "Специалист";

        public DateTime HireDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<OrderAssignment> OrderAssignments { get; set; } = new List<OrderAssignment>();
    }
}