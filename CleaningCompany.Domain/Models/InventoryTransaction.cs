using CleaningCompany.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleaningCompany.Domain.Models
{
    public class InventoryTransaction
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("InventoryItem")]
        public int InventoryItemId { get; set; }
        public virtual InventoryItem InventoryItem { get; set; } = null!;

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        public TransactionType TransactionType { get; set; }

        public decimal Quantity { get; set; }

        [ForeignKey("Order")]
        public int? OrderId { get; set; }
        public virtual Order? Order { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}