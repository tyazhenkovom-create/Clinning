using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class ObjectsWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private int _clientId;

        public ObjectsWindow(int clientId)
        {
            InitializeComponent();
            _clientId = clientId;

            var client = _context.Clients.Find(clientId);
            ClientNameTextBlock.Text = $"Объекты: {client?.FullName ?? "Неизвестно"}";

            LoadObjects();
        }

        private void LoadObjects()
        {
            var objects = _context.CleaningObjects
                .Where(o => o.ClientId == _clientId)
                .ToList();
            ObjectsDataGrid.ItemsSource = objects;
        }

        private void AddObject_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ObjectEditWindow(_clientId);
            if (dialog.ShowDialog() == true)
            {
                LoadObjects();
            }
        }

        private void EditObject_Click(object sender, RoutedEventArgs e)
        {
            var obj = (CleaningObject)((Button)sender).DataContext;
            var dialog = new ObjectEditWindow(_clientId, obj);
            if (dialog.ShowDialog() == true)
            {
                LoadObjects();
            }
        }

        private void DeleteObject_Click(object sender, RoutedEventArgs e)
        {
            var obj = (CleaningObject)((Button)sender).DataContext;

            var result = MessageBox.Show(
                $"Удалить объект по адресу {obj.Address}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _context.CleaningObjects.Remove(obj);
                _context.SaveChanges();
                LoadObjects();
            }
        }
    }
}