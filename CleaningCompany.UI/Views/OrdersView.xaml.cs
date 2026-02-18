using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using MaterialDesignThemes.Wpf;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class OrdersView : UserControl
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public OrdersView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = _context.Orders
                .Include(o => o.CleaningObject)
                .ThenInclude(co => co.Client)
                .Include(o => o.ServiceType)
                .OrderByDescending(o => o.ScheduledDate)
                .ToList();

            OrdersDataGrid.ItemsSource = orders;
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrderEditWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void Assign_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)((Button)sender).DataContext;
            var dialog = new AssignCleanersWindow(order.Id);
            if (dialog.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void StartWork_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)((Button)sender).DataContext;
            order.Status = OrderStatus.В_работе;
            _context.SaveChanges();
            LoadOrders();
        }

        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)((Button)sender).DataContext;
            order.Status = OrderStatus.Выполнен;
            _context.SaveChanges();
            LoadOrders();
        }

        private void Payment_Click(object sender, RoutedEventArgs e)
        {
            var order = (Order)((Button)sender).DataContext;
            var dialog = new PaymentWindow(order);
            if (dialog.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (StatusFilter == null || DateFilter == null) return;
            ApplyFilters();
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            StatusFilter.SelectedIndex = 0;
            DateFilter.SelectedDate = null;
            LoadOrders();
        }

        private void ApplyFilters()
        {
            if (StatusFilter == null || DateFilter == null) return;

            var query = _context.Orders
                .Include(o => o.CleaningObject)
                .ThenInclude(co => co.Client)
                .Include(o => o.ServiceType)
                .AsQueryable();

            if (StatusFilter.SelectedItem is ComboBoxItem statusItem && statusItem.Content.ToString() != "Все")
            {
                if (Enum.TryParse<OrderStatus>(statusItem.Content.ToString()!.Replace(" ", "_"), out var status))
                {
                    query = query.Where(o => o.Status == status);
                }
            }

            if (DateFilter.SelectedDate.HasValue)
            {
                var date = DateFilter.SelectedDate.Value;
                query = query.Where(o => o.ScheduledDate.Date == date.Date);
            }

            OrdersDataGrid.ItemsSource = query.OrderByDescending(o => o.ScheduledDate).ToList();
        }
    }
}