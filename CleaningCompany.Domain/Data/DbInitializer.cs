using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;

namespace CleaningCompany.Domain.Data
{
    public static class DbInitializer
    {
        public static void Initialize(CleaningDbContext context)
        {
            
            context.Database.EnsureCreated();

           if (context.Clients.Any())
            {
                return;
            }

            // 1. Клиенты
            var clients = new Client[]
            {
                new Client { FullName = "Иванов Иван Иванович", Phone = "+79161234567", Email = "ivanov@mail.ru", ClientType = "Физическое лицо" },
                new Client { FullName = "ООО \"Чистота\"", Phone = "+79169876543", Email = "info@chistota.ru", ClientType = "Юридическое лицо" },
                new Client { FullName = "Петрова Мария Сергеевна", Phone = "+79162345678", Email = "petrova@mail.ru", ClientType = "Физическое лицо" },
                new Client { FullName = "ИП Сидоров А.В.", Phone = "+79163456789", Email = "sidorov@mail.ru", ClientType = "Юридическое лицо" }
            };
            context.Clients.AddRange(clients);
            context.SaveChanges(); 

            // 2. Объекты 
            var objects = new CleaningObject[]
            {
                new CleaningObject { Address = "ул. Ленина, 15, кв. 45", ObjectType = "Квартира", SquareMeters = 65, SpecialInstructions = "Есть домашние животные", ClientId = 1 },
                new CleaningObject { Address = "пр. Мира, 42, офис 301", ObjectType = "Офис", SquareMeters = 120, SpecialInstructions = "Ключи у охраны", ClientId = 2 },
                new CleaningObject { Address = "ул. Гагарина, 8, кв. 12", ObjectType = "Квартира", SquareMeters = 54, ClientId = 3 },
                new CleaningObject { Address = "ул. Пушкина, 25, ТЦ \"Центральный\"", ObjectType = "Торговый центр", SquareMeters = 200, SpecialInstructions = "Работать ночью", ClientId = 4 },
                new CleaningObject { Address = "ул. Садовая, 10, кв. 78", ObjectType = "Квартира", SquareMeters = 42, ClientId = 1 }
            };
            context.CleaningObjects.AddRange(objects);
            context.SaveChanges(); 

            // 3. Клинеры
            var cleaners = new Cleaner[]
            {
                new Cleaner { FullName = "Смирнов Алексей Петрович", Phone = "+79161111111", PassportData = "4515 123456", Qualification = "Эксперт", IsActive = true },
                new Cleaner { FullName = "Козлова Елена Викторовна", Phone = "+79162222222", PassportData = "4515 654321", Qualification = "Специалист", IsActive = true },
                new Cleaner { FullName = "Морозов Дмитрий Андреевич", Phone = "+79163333333", PassportData = "4515 111222", Qualification = "Специалист", IsActive = true },
                new Cleaner { FullName = "Волкова Анна Михайловна", Phone = "+79164444444", PassportData = "4515 333444", Qualification = "Стажёр", IsActive = true },
                new Cleaner { FullName = "Попов Сергей Иванович", Phone = "+79165555555", PassportData = "4515 555666", Qualification = "Специалист", IsActive = true }
            };
            context.Cleaners.AddRange(cleaners);
            context.SaveChanges(); 

            // 4. Инвентарь
            var inventory = new InventoryItem[]
            {
                new InventoryItem { Name = "Моющее средство \"Мистер Пропер\"", Category = "Химия", UnitOfMeasure = "л", CurrentQuantity = 15, MinQuantity = 5, Supplier = "ООО \"Бытхим\"" },
                new InventoryItem { Name = "Средство для стёкол", Category = "Химия", UnitOfMeasure = "л", CurrentQuantity = 8, MinQuantity = 3, Supplier = "ООО \"Бытхим\"" },
                new InventoryItem { Name = "Универсальный очиститель", Category = "Химия", UnitOfMeasure = "л", CurrentQuantity = 12, MinQuantity = 5, Supplier = "ООО \"Чистюля\"" },
                new InventoryItem { Name = "Швабра с отжимом", Category = "Инвентарь", UnitOfMeasure = "шт", CurrentQuantity = 12, MinQuantity = 5, Supplier = "ИП Иванов" },
                new InventoryItem { Name = "Швабра для мытья окон", Category = "Инвентарь", UnitOfMeasure = "шт", CurrentQuantity = 8, MinQuantity = 3, Supplier = "ИП Иванов" },
                new InventoryItem { Name = "Пылесос промышленный", Category = "Оборудование", UnitOfMeasure = "шт", CurrentQuantity = 3, MinQuantity = 1, Supplier = "ООО \"Профтехника\"" },
                new InventoryItem { Name = "Перчатки резиновые", Category = "Инвентарь", UnitOfMeasure = "пар", CurrentQuantity = 50, MinQuantity = 20, Supplier = "ООО \"Медстандарт\"" },
                new InventoryItem { Name = "Тряпки микрофибра", Category = "Инвентарь", UnitOfMeasure = "шт", CurrentQuantity = 100, MinQuantity = 30, Supplier = "ИП Иванов" }
            };
            context.InventoryItems.AddRange(inventory);
            context.SaveChanges();

            // 5. Заказы 
            var orders = new Order[]
            {
                new Order { ScheduledDate = DateTime.Today.AddDays(1), ScheduledTime = new TimeSpan(9, 0, 0), CleanersCount = 2, TotalCost = 7800, Status = OrderStatus.Новый, ObjectId = 1, ServiceTypeId = 2 },
                new Order { ScheduledDate = DateTime.Today.AddDays(2), ScheduledTime = new TimeSpan(10, 0, 0), CleanersCount = 3, TotalCost = 18000, Status = OrderStatus.Новый, ObjectId = 2, ServiceTypeId = 2 },
                new Order { ScheduledDate = DateTime.Today.AddDays(3), ScheduledTime = new TimeSpan(14, 0, 0), CleanersCount = 1, TotalCost = 2700, Status = OrderStatus.Новый, ObjectId = 3, ServiceTypeId = 1 },
                new Order { ScheduledDate = DateTime.Today.AddDays(1), ScheduledTime = new TimeSpan(18, 0, 0), CleanersCount = 4, TotalCost = 30000, Status = OrderStatus.Назначен, ObjectId = 4, ServiceTypeId = 3 }
            };
            context.Orders.AddRange(orders);
            context.SaveChanges(); 

            // 6. Назначения 
            var assignments = new OrderAssignment[]
            {
                new OrderAssignment { OrderId = 4, CleanerId = 1 },
                new OrderAssignment { OrderId = 4, CleanerId = 2 }
            };
            context.OrderAssignments.AddRange(assignments);
            context.SaveChanges(); 

            // 7. Транзакции инвентаря 
            var transactions = new InventoryTransaction[]
            {
                new InventoryTransaction { InventoryItemId = 1, TransactionType = TransactionType.Приход, Quantity = 20, Notes = "Поступление от поставщика" },
                new InventoryTransaction { InventoryItemId = 2, TransactionType = TransactionType.Приход, Quantity = 10, Notes = "Поступление от поставщика" },
                new InventoryTransaction { InventoryItemId = 5, TransactionType = TransactionType.Расход, Quantity = 2, OrderId = 1, Notes = "Расход на заказ №1" },
                new InventoryTransaction { InventoryItemId = 1, TransactionType = TransactionType.Расход, Quantity = 3, OrderId = 4, Notes = "Расход на заказ №4" }
            };
            context.InventoryTransactions.AddRange(transactions);
            context.SaveChanges();
        }
    }
}