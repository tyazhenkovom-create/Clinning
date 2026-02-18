using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Models;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CleaningCompany.UI.Views
{
    public partial class CleanersView : UserControl
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public CleanersView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCleaners();
        }

        private void LoadCleaners()
        {
            var cleaners = _context.Cleaners
                .OrderByDescending(c => c.HireDate)
                .ToList();
            CleanersDataGrid.ItemsSource = cleaners;
        }

        private void AddCleaner_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CleanerEditWindow();
            if (dialog.ShowDialog() == true)
            {
                LoadCleaners();
            }
        }

        private void EditCleaner_Click(object sender, RoutedEventArgs e)
        {
            var cleaner = (Cleaner)((Button)sender).DataContext;
            var dialog = new CleanerEditWindow(cleaner);
            if (dialog.ShowDialog() == true)
            {
                LoadCleaners();
            }
        }

        private void DeleteCleaner_Click(object sender, RoutedEventArgs e)
        {
            var cleaner = (Cleaner)((Button)sender).DataContext;

            var result = MessageBox.Show(
                $"Удалить клинера {cleaner.FullName}?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _context.Cleaners.Remove(cleaner);
                _context.SaveChanges();
                LoadCleaners();
            }
        }
    }
}