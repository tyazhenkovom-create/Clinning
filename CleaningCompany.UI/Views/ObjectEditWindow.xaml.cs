using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class ObjectEditWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private CleaningObject? _object;
        private int _clientId;

        public ObjectEditWindow(int clientId, CleaningObject? obj = null)
        {
            InitializeComponent();
            _clientId = clientId;
            _object = obj;

            if (_object != null)
            {
                TitleTextBlock.Text = "Редактирование объекта";
                LoadObjectData();
            }
            else
            {
                ObjectTypeComboBox.SelectedIndex = 0;
            }
        }

        private void LoadObjectData()
        {
            AddressTextBox.Text = _object!.Address;
            SquareMetersTextBox.Text = _object.SquareMeters.ToString();
            InstructionsTextBox.Text = _object.SpecialInstructions;

            foreach (ComboBoxItem item in ObjectTypeComboBox.Items)
            {
                if (item.Content.ToString() == _object.ObjectType)
                {
                    ObjectTypeComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AddressTextBox.Text) || AddressTextBox.Text == "Адрес объекта")
            {
                ErrorTextBlock.Text = "Введите адрес объекта";
                return;
            }

            if (!decimal.TryParse(SquareMetersTextBox.Text, out decimal squareMeters) || squareMeters <= 0)
            {
                ErrorTextBlock.Text = "Введите корректную площадь (число больше 0)";
                return;
            }

            if (_object == null)
            {
                _object = new CleaningObject
                {
                    ClientId = _clientId,
                    Address = AddressTextBox.Text.Trim(),
                    ObjectType = ((ComboBoxItem)ObjectTypeComboBox.SelectedItem).Content.ToString()!,
                    SquareMeters = squareMeters,
                    SpecialInstructions = string.IsNullOrWhiteSpace(InstructionsTextBox.Text) || InstructionsTextBox.Text == "Особые пожелания (необязательно)" ? null : InstructionsTextBox.Text.Trim()
                };
                _context.CleaningObjects.Add(_object);
            }
            else
            {
                _object.Address = AddressTextBox.Text.Trim();
                _object.ObjectType = ((ComboBoxItem)ObjectTypeComboBox.SelectedItem).Content.ToString()!;
                _object.SquareMeters = squareMeters;
                _object.SpecialInstructions = string.IsNullOrWhiteSpace(InstructionsTextBox.Text) || InstructionsTextBox.Text == "Особые пожелания (необязательно)" ? null : InstructionsTextBox.Text.Trim();
            }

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