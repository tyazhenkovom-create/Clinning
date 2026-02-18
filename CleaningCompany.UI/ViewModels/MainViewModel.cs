using System.Windows.Input;
using CleaningCompany.UI.Views;

namespace CleaningCompany.UI.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object? _currentView;
        public object? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private string _currentTitle = "Главная";
        public string CurrentTitle
        {
            get => _currentTitle;
            set => SetProperty(ref _currentTitle, value);
        }

        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowClientsCommand { get; }
        public ICommand ShowOrdersCommand { get; }
        public ICommand ShowCleanersCommand { get; }
        public ICommand ShowInventoryCommand { get; }
        public ICommand ShowReportsCommand { get; }

        public MainViewModel()
        {
            ShowDashboardCommand = new RelayCommand(_ => ShowDashboard());
            ShowClientsCommand = new RelayCommand(_ => ShowClients());
            ShowOrdersCommand = new RelayCommand(_ => ShowOrders());
            ShowCleanersCommand = new RelayCommand(_ => ShowCleaners());
            ShowInventoryCommand = new RelayCommand(_ => ShowInventory());
            ShowReportsCommand = new RelayCommand(_ => ShowReports());

            ShowDashboard();
        }

        private void ShowDashboard()
        {
            CurrentView = new CleaningCompany.UI.Views.DashboardView();
            CurrentTitle = "Главная панель";
        }

        private void ShowClients()
        {
            CurrentView = new CleaningCompany.UI. Views.ClientsView();
            CurrentTitle = "Клиенты и объекты";
        }

        private void ShowOrders()
        {
            CurrentView = new CleaningCompany.UI.Views.OrdersView();
            CurrentTitle = "Заказы";
        }

        private void ShowCleaners()
        {
            CurrentView = new CleaningCompany.UI.Views.CleanersView();
            CurrentTitle = "Клинеры";
        }

        private void ShowInventory()
        {
            CurrentView = new CleaningCompany.UI.Views.InventoryView();
            CurrentTitle = "Инвентарь";
        }

        private void ShowReports()
        {
            CurrentView = new CleaningCompany.UI.Views.ReportsView();
            CurrentTitle = "Отчёты";
        }
    }
}