using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class PaymentWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private Order _order;

        public PaymentWindow(Order order)
        {
            InitializeComponent();
            _order = order;

            OrderInfoTextBlock.Text = $"Заказ №{order.Id}: {order.CleaningObject.Address}";
            AmountTextBlock.Text = $"{order.TotalCost:N0} ₽";
        }

        private void Pay_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем, не оплачен ли уже заказ
            var existingPayment = _context.Payments.FirstOrDefault(p => p.OrderId == _order.Id);
            if (existingPayment != null)
            {
                MessageBox.Show("Этот заказ уже оплачен!");
                DialogResult = true;
                Close();
                return;
            }

            var paymentMethod = ((ComboBoxItem)PaymentMethodComboBox.SelectedItem).Content.ToString();

            PaymentMethod method = paymentMethod switch
            {
                "Наличные" => PaymentMethod.Наличные,
                "Карта" => PaymentMethod.Карта,
                "Перевод" => PaymentMethod.Перевод,
                _ => PaymentMethod.Наличные
            };

            var payment = new Payment
            {
                OrderId = _order.Id,
                Amount = _order.TotalCost,
                PaymentMethod = method,
                Status = PaymentStatus.Успешно,
                TransactionId = Guid.NewGuid().ToString(),
                PaymentDate = DateTime.Now
            };

            _context.Payments.Add(payment);

            _order.Status = OrderStatus.Оплачен;
            _context.SaveChanges();

            MessageBox.Show("Оплата успешно проведена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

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