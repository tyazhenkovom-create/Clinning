using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace CleaningCompany.Domain.Data
{
    public class CleaningDbContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<CleaningObject> CleaningObjects { get; set; }
        public DbSet<Cleaner> Cleaners { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderAssignment> OrderAssignments { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=cleaning_company.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed данных для типов услуг
            modelBuilder.Entity<ServiceType>().HasData(
                new ServiceType
                {
                    Id = 1,
                    Name = "Поддерживающая уборка",
                    Description = "Ежедневная/еженедельная уборка",
                    BasePricePerSquareMeter = 50,
                    EstimatedTimePerSquareMeter = 2
                },
                new ServiceType
                {
                    Id = 2,
                    Name = "Генеральная уборка",
                    Description = "Глубокая уборка всех поверхностей",
                    BasePricePerSquareMeter = 120,
                    EstimatedTimePerSquareMeter = 5
                },
                new ServiceType
                {
                    Id = 3,
                    Name = "Послеремонтная уборка",
                    Description = "Уборка после строительных работ",
                    BasePricePerSquareMeter = 150,
                    EstimatedTimePerSquareMeter = 8
                },
                new ServiceType
                {
                    Id = 4,
                    Name = "Мойка окон",
                    Description = "Мытьё окон и витрин",
                    BasePricePerSquareMeter = 80,
                    EstimatedTimePerSquareMeter = 3
                }
            );

            // Настройка связей и ограничений
            modelBuilder.Entity<OrderAssignment>()
                .HasIndex(oa => new { oa.OrderId, oa.CleanerId })
                .IsUnique();

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.OrderId)
                .IsUnique();

            modelBuilder.Entity<Client>()
                .HasIndex(c => c.Phone)
                .IsUnique();
        }
    }
}