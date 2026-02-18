using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using CleaningCompany.Domain.Models;
using System;
using System.Windows;

namespace CleaningCompany.UI.Views
{
    public partial class InventoryTransactionWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private int _itemId;
        private bool _isIncoming;
        private InventoryItem _item;

        public InventoryTransactionWindow(int itemId, bool isIncoming)
        {
            InitializeComponent();
            _itemId = itemId;
            _isIncoming = isIncoming;
            _item = _context.InventoryItems.Find(itemId)!;

            TitleTextBlock.Text = isIncoming ? "Приход инвентаря" : "Расход инвентаря";
            ItemNameTextBlock.Text = _item.Name;
            CurrentStockTextBlock.Text = $"Текущий остаток: {_item.CurrentQuantity} {_item.UnitOfMeasure}";
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(QuantityTextBox.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество");
                return;
            }

            if (!_isIncoming && quantity > _item.CurrentQuantity)
            {
                MessageBox.Show("Недостаточно на складе");
                return;
            }

            var transaction = new InventoryTransaction
            {
                InventoryItemId = _itemId,
                Quantity = quantity,
                TransactionType = _isIncoming ? TransactionType.Приход : TransactionType.Расход,
                TransactionDate = DateTime.Now,
                Notes = NotesTextBox.Text == "Примечание (необязательно)" ? null : NotesTextBox.Text
            };

            _context.InventoryTransactions.Add(transaction);

            if (_isIncoming)
                _item.CurrentQuantity += quantity;
            else
                _item.CurrentQuantity -= quantity;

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