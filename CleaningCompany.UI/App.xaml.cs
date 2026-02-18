using CleaningCompany.Domain.Data;
using System.Windows;

namespace CleaningCompany.UI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных
            using (var context = new CleaningDbContext())
            {
                context.Database.EnsureCreated();
            }

            // Запуск главного окна
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}