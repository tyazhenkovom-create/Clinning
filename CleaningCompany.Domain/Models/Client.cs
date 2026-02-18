using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleaningCompany.Domain.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Email { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string ClientType { get; set; } = "Физическое лицо";

        public virtual ICollection<CleaningObject> Objects { get; set; } = new List<CleaningObject>();
    }
}