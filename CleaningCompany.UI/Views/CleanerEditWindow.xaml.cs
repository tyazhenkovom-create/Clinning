using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class CleanerEditWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private Cleaner? _cleaner;

        public CleanerEditWindow(Cleaner? cleaner = null)
        {
            InitializeComponent();
            _cleaner = cleaner;

            if (_cleaner != null)
            {
                TitleTextBlock.Text = "Редактирование клинера";
                LoadCleanerData();
            }
        }

        private void LoadCleanerData()
        {
            FullNameTextBox.Text = _cleaner!.FullName;
            PhoneTextBox.Text = _cleaner.Phone;
            PassportTextBox.Text = _cleaner.PassportData;
            IsActiveCheckBox.IsChecked = _cleaner.IsActive;

            foreach (ComboBoxItem item in QualificationComboBox.Items)
            {
                if (item.Content.ToString() == _cleaner.Qualification)
                {
                    QualificationComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) || FullNameTextBox.Text == "ФИО")
            {
                ErrorTextBlock.Text = "Введите ФИО";
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text) || PhoneTextBox.Text == "Телефон")
            {
                ErrorTextBlock.Text = "Введите телефон";
                return;
            }

            if (_cleaner == null)
            {
                _cleaner = new Cleaner
                {
                    FullName = FullNameTextBox.Text.Trim(),
                    Phone = PhoneTextBox.Text.Trim(),
                    PassportData = string.IsNullOrWhiteSpace(PassportTextBox.Text) || PassportTextBox.Text == "Паспортные данные" ? "" : PassportTextBox.Text.Trim(),
                    Qualification = ((ComboBoxItem)QualificationComboBox.SelectedItem).Content.ToString()!,
                    IsActive = IsActiveCheckBox.IsChecked ?? true
                };
                _context.Cleaners.Add(_cleaner);
            }
            else
            {
                _cleaner.FullName = FullNameTextBox.Text.Trim();
                _cleaner.Phone = PhoneTextBox.Text.Trim();
                _cleaner.PassportData = string.IsNullOrWhiteSpace(PassportTextBox.Text) || PassportTextBox.Text == "Паспортные данные" ? "" : PassportTextBox.Text.Trim();
                _cleaner.Qualification = ((ComboBoxItem)QualificationComboBox.SelectedItem).Content.ToString()!;
                _cleaner.IsActive = IsActiveCheckBox.IsChecked ?? true;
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