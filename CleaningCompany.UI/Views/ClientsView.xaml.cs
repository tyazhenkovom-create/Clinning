using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class ClientsView : UserControl
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public ClientsView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            var clients = _context.Clients
                .OrderByDescending(c => c.RegistrationDate)
                .ToList();
            ClientsDataGrid.ItemsSource = clients;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = SearchTextBox.Text.ToLower();
            var filtered = _context.Clients
                .Where(c => c.FullName.ToLower().Contains(search) ||
                           c.Phone.Contains(search))
                .OrderByDescending(c => c.RegistrationDate)
                .ToList();
            ClientsDataGrid.ItemsSource = filtered;
        }

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ClientEditWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)((Button)sender).DataContext;
            var dialog = new ClientEditWindow(client);
            if (dialog.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void ViewObjects_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)((Button)sender).DataContext;
            var dialog = new ObjectsWindow(client.Id);
            dialog.ShowDialog();
        }

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            var client = (Client)((Button)sender).DataContext;

            var result = MessageBox.Show(
                $"Удалить клиента {client.FullName}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _context.Clients.Remove(client);
                _context.SaveChanges();
                LoadClients();
            }
        }
    }
}