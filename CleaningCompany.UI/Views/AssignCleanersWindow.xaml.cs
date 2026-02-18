using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;

namespace CleaningCompany.UI.Views
{
    public partial class AssignCleanersWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private int _orderId;
        private Order _order;

        public AssignCleanersWindow(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            _order = _context.Orders
                .Include(o => o.CleaningObject)
                .Include(o => o.ServiceType)
                .First(o => o.Id == orderId);

            OrderInfoTextBlock.Text = $"Заказ №{_order.Id}: {_order.CleaningObject.Address}, {_order.ScheduledDate:dd.MM.yyyy}";

            LoadAvailableCleaners();
        }

        private void LoadAvailableCleaners()
        {
            var busyCleanerIds = _context.OrderAssignments
                .Where(oa => oa.Order.ScheduledDate == _order.ScheduledDate)
                .Select(oa => oa.CleanerId)
                .ToList();

            var availableCleaners = _context.Cleaners
                .Where(c => c.IsActive && !busyCleanerIds.Contains(c.Id))
                .ToList();

            CleanersListBox.ItemsSource = availableCleaners;
        }

        private void Assign_Click(object sender, RoutedEventArgs e)
        {
            var selectedCleaners = CleanersListBox.SelectedItems.Cast<Cleaner>().ToList();

            if (selectedCleaners.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного клинера");
                return;
            }

            if (selectedCleaners.Count > _order.CleanersCount)
            {
                MessageBox.Show($"Выбрано слишком много клинеров. Максимум: {_order.CleanersCount}");
                return;
            }

            foreach (var cleaner in selectedCleaners)
            {
                _context.OrderAssignments.Add(new OrderAssignment
                {
                    OrderId = _orderId,
                    CleanerId = cleaner.Id,
                    AssignmentDate = DateTime.Now
                });
            }

            _order.Status = OrderStatus.Назначен;
            _context.SaveChanges();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}