using CleaningCompany.Domain.Data;
using System.Windows;

namespace CleaningCompany.UI
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных с тестовыми данными
            using (var context = new CleaningDbContext())
            {
                DbInitializer.Initialize(context);
            }

            // Запуск главного окна
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}