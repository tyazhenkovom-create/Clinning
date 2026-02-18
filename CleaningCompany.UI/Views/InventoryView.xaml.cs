using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CleaningCompany.Domain.Enums;

namespace CleaningCompany.UI.Views
{
    public partial class InventoryView : UserControl
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public InventoryView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadInventory();
        }

        private void LoadInventory()
        {
            var items = _context.InventoryItems.ToList();
            InventoryDataGrid.ItemsSource = items;
        }

        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            // Заглушка для добавления новой позиции
            MessageBox.Show("Добавление новой позиции - в разработке");
        }

        private void AddStock_Click(object sender, RoutedEventArgs e)
        {
            var item = (InventoryItem)InventoryDataGrid.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("Выберите позицию");
                return;
            }

            var dialog = new InventoryTransactionWindow(item.Id, true);
            if (dialog.ShowDialog() == true)
            {
                LoadInventory();
            }
        }

        private void RemoveStock_Click(object sender, RoutedEventArgs e)
        {
            var item = (InventoryItem)InventoryDataGrid.SelectedItem;
            if (item == null)
            {
                MessageBox.Show("Выберите позицию");
                return;
            }

            var dialog = new InventoryTransactionWindow(item.Id, false);
            if (dialog.ShowDialog() == true)
            {
                LoadInventory();
            }
        }
    }
}