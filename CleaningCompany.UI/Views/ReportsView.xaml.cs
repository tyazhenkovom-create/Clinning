using CleaningCompany.Domain.Data;
using CleaningCompany.Domain.Enums;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;


namespace CleaningCompany.UI.Views
{
    public partial class ReportsView : UserControl
    {
        private CleaningDbContext _context = new CleaningDbContext();

        public ReportsView()
        {
            InitializeComponent();
            StartDatePicker.SelectedDate = DateTime.Today.AddMonths(-1);
            EndDatePicker.SelectedDate = DateTime.Today;
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var startDate = StartDatePicker.SelectedDate ?? DateTime.Today.AddMonths(-1);
            var endDate = EndDatePicker.SelectedDate ?? DateTime.Today;
            var reportType = ((ComboBoxItem)ReportTypeComboBox.SelectedItem).Content.ToString();

            DataTable dataTable = new DataTable();

            switch (reportType)
            {
                case "Выручка за период":
                    GenerateRevenueReport(dataTable, startDate, endDate);
                    break;
                case "Загрузка клинеров":
                    GenerateCleanersLoadReport(dataTable, startDate, endDate);
                    break;
                case "Популярность услуг":
                    GenerateServicesReport(dataTable, startDate, endDate);
                    break;
            }

            ReportDataGrid.ItemsSource = dataTable.DefaultView;
        }

        private void GenerateRevenueReport(DataTable table, DateTime start, DateTime end)
        {
            table.Columns.Add("Период");
            table.Columns.Add("Количество заказов");
            table.Columns.Add("Выручка", typeof(decimal));

            var orders = _context.Orders
                .Where(o => o.Status == OrderStatus.Оплачен && o.OrderDate >= start && o.OrderDate <= end)
                .ToList();

            table.Rows.Add(
                $"{start:dd.MM.yyyy} - {end:dd.MM.yyyy}",
                orders.Count,
                orders.Sum(o => o.TotalCost)
            );
        }

        private void GenerateCleanersLoadReport(DataTable table, DateTime start, DateTime end)
        {
            table.Columns.Add("Клинер");
            table.Columns.Add("Количество заказов", typeof(int));

            var cleaners = _context.Cleaners
                .Select(c => new
                {
                    c.FullName,
                    Count = c.OrderAssignments.Count(oa => oa.Order.ScheduledDate >= start && oa.Order.ScheduledDate <= end)
                })
                .ToList();

            foreach (var c in cleaners)
            {
                table.Rows.Add(c.FullName, c.Count);
            }
        }

        private void GenerateServicesReport(DataTable table, DateTime start, DateTime end)
        {
            table.Columns.Add("Услуга");
            table.Columns.Add("Количество", typeof(int));
            table.Columns.Add("Сумма", typeof(decimal));

            var services = _context.Orders
                .Where(o => o.OrderDate >= start && o.OrderDate <= end)
                .GroupBy(o => o.ServiceType.Name)
                .Select(g => new { Service = g.Key, Count = g.Count(), Sum = g.Sum(o => o.TotalCost) })
                .ToList();

            foreach (var s in services)
            {
                table.Rows.Add(s.Service, s.Count, s.Sum);
            }
        }

        private void ExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (ReportDataGrid.ItemsSource == null)
            {
                MessageBox.Show("Сначала сформируйте отчёт");
                return;
            }

            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Отчет_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Отчет");

                        // Заголовки
                        for (int i = 0; i < ReportDataGrid.Columns.Count; i++)
                        {
                            worksheet.Cell(1, i + 1).Value = ((DataGridColumn)ReportDataGrid.Columns[i]).Header.ToString();
                        }

                        // Данные
                        var dataView = (System.Data.DataView)ReportDataGrid.ItemsSource;
                        for (int row = 0; row < dataView.Count; row++)
                        {
                            for (int col = 0; col < dataView.Table.Columns.Count; col++)
                            {
                                worksheet.Cell(row + 2, col + 1).Value = dataView[row][col]?.ToString();
                            }
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(saveDialog.FileName);
                    }

                    MessageBox.Show("Отчёт сохранён успешно!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        }
    }
}