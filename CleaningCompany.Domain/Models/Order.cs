using CleaningCompany.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleaningCompany.Domain.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime ScheduledDate { get; set; }

        public TimeSpan ScheduledTime { get; set; }

        public int CleanersCount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Новый;

        [ForeignKey("CleaningObject")]
        public int ObjectId { get; set; }
        public virtual CleaningObject CleaningObject { get; set; } = null!;

        [ForeignKey("ServiceType")]
        public int ServiceTypeId { get; set; }
        public virtual ServiceType ServiceType { get; set; } = null!;

        public virtual ICollection<OrderAssignment> OrderAssignments { get; set; } = new List<OrderAssignment>();
        public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();
        public virtual Payment? Payment { get; set; }
    }
}