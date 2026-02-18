using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class OrderEditWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public OrderEditWindow()
        {
            InitializeComponent();
            LoadData();

            DatePicker.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void LoadData()
        {
            ClientComboBox.ItemsSource = _context.Clients.ToList();
            ClientComboBox.DisplayMemberPath = "FullName";
            ClientComboBox.SelectedValuePath = "Id";

            ServiceTypeComboBox.ItemsSource = _context.ServiceTypes.ToList();
            ServiceTypeComboBox.DisplayMemberPath = "Name";
            ServiceTypeComboBox.SelectedValuePath = "Id";
        }

        private void ClientComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientComboBox == null || ObjectComboBox == null) return;

            if (ClientComboBox.SelectedItem is Client client)
            {
                ObjectComboBox.ItemsSource = _context.CleaningObjects
                    .Where(o => o.ClientId == client.Id)
                    .ToList();
                ObjectComboBox.DisplayMemberPath = "Address";
                ObjectComboBox.SelectedValuePath = "Id";
            }
            CalculateCost(null, null);
        }

        private void CalculateCost(object? sender, EventArgs? e)
        {
            if (CostTextBlock == null) return;

            if (ObjectComboBox?.SelectedItem is CleaningObject obj &&
                ServiceTypeComboBox?.SelectedItem is ServiceType service)
            {
                var cost = obj.SquareMeters * service.BasePricePerSquareMeter;
                CostTextBlock.Text = $"{cost:N0} ₽";
            }
            else
            {
                CostTextBlock.Text = "0 ₽";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (ClientComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите клиента";
                return;
            }
            if (ObjectComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите объект";
                return;
            }
            if (ServiceTypeComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите тип услуги";
                return;
            }
            if (!DatePicker.SelectedDate.HasValue)
            {
                ErrorTextBlock.Text = "Выберите дату";
                return;
            }

            if (!TimeSpan.TryParse(TimeTextBox.Text, out TimeSpan time))
            {
                ErrorTextBlock.Text = "Введите корректное время (например, 09:00)";
                return;
            }

            var obj = (CleaningObject)ObjectComboBox.SelectedItem;
            var service = (ServiceType)ServiceTypeComboBox.SelectedItem;

            var order = new Order
            {
                ObjectId = obj.Id,
                ServiceTypeId = service.Id,
                ScheduledDate = DatePicker.SelectedDate.Value,
                ScheduledTime = time,
                CleanersCount = (int)CleanersSlider.Value,
                TotalCost = obj.SquareMeters * service.BasePricePerSquareMeter,
                Status = OrderStatus.Новый
            };

            _context.Orders.Add(order);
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