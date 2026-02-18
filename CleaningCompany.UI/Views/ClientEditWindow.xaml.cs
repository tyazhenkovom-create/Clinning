using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class ClientEditWindow : Window
    {
        private CleaningDbContext _context = new CleaningDbContext();
        private Client? _client;

        public ClientEditWindow(Client? client = null)
        {
            InitializeComponent();
            _client = client;

            if (_client != null)
            {
                TitleTextBlock.Text = "Редактирование клиента";
                LoadClientData();
            }
            else
            {
                ClientTypeComboBox.SelectedIndex = 0;
            }
        }

        private void LoadClientData()
        {
            FullNameTextBox.Text = _client!.FullName;
            PhoneTextBox.Text = _client.Phone;
            EmailTextBox.Text = _client.Email;

            foreach (ComboBoxItem item in ClientTypeComboBox.Items)
            {
                if (item.Content.ToString() == _client.ClientType)
                {
                    ClientTypeComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text) || FullNameTextBox.Text == "ФИО или название организации")
            {
                ErrorTextBlock.Text = "Введите ФИО или название организации";
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text) || PhoneTextBox.Text == "Телефон")
            {
                ErrorTextBlock.Text = "Введите телефон";
                return;
            }

            int currentId = _client?.Id ?? 0;

            var phoneExists = _context.Clients
                .Any(c => c.Phone == PhoneTextBox.Text && c.Id != currentId);

            if (phoneExists)
            {
                ErrorTextBlock.Text = "Клиент с таким телефоном уже существует";
                return;
            }

            if (_client == null)
            {
                _client = new Client
                {
                    FullName = FullNameTextBox.Text.Trim(),
                    Phone = PhoneTextBox.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) || EmailTextBox.Text == "Email (необязательно)" ? null : EmailTextBox.Text.Trim(),
                    ClientType = ((ComboBoxItem)ClientTypeComboBox.SelectedItem).Content.ToString()!
                };
                _context.Clients.Add(_client);
            }
            else
            {
                _client.FullName = FullNameTextBox.Text.Trim();
                _client.Phone = PhoneTextBox.Text.Trim();
                _client.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) || EmailTextBox.Text == "Email (необязательно)" ? null : EmailTextBox.Text.Trim();
                _client.ClientType = ((ComboBoxItem)ClientTypeComboBox.SelectedItem).Content.ToString()!;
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