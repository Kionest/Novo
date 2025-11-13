using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Shell;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using Microsoft.Win32;

namespace Новотек
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private   NovoEntities _context = new NovoEntities();
        NovoEntities db;
        public MainWindow()
        {
            InitializeComponent();

            db = new NovoEntities();
        }

        private void ShowProperties_Click(object sender, RoutedEventArgs e)
        {
            Недвижимость недвижимость = new Недвижимость();
            недвижимость.Show();

        }

        private void ShowTenants_Click(object sender, RoutedEventArgs e)
        {
            Арендодатели арендодатели = new Арендодатели();
            арендодатели.Show();
        }

        private void ShowContracts_Click(object sender, RoutedEventArgs e)
        {

            Контракты контракты = new Контракты();
            контракты.Show();


        }

        private void ShowPaymants_Click(object sender, RoutedEventArgs e)
        {
            Платежи платежи = new Платежи();
            платежи.Show();
        }


        private void CmbReports_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (cmbReports == null || pnlStatusFilter == null)
                return;

            pnlStatusFilter.Visibility = cmbReports.SelectedIndex == 3 ?
                Visibility.Visible : Visibility.Collapsed;
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            if (cmbReports.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип отчета");
                return;
            }

            var selectedReport = (cmbReports.SelectedItem as ComboBoxItem)?.Content.ToString();

            try
            {
                switch (selectedReport)
                {
                    case "Активные договоры аренды":
                        ShowActiveContractsReport();
                        break;
                    case "Финансовый отчет":
                        ShowFinancialReport();
                        break;
                    case "Просроченные платежи":
                        ShowOverduePaymentsReport();
                        break;
                    case "Объекты по статусу":
                        ShowPropertiesByStatusReport();
                        break;
                    case "Ежемесячная статистика":
                        ShowMonthlyStatisticsReport();
                        break;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void ShowActiveContractsReport()
        {
            var report = _context.Contracts
                .Include("Properties1")
                .Include("Tenants")
                .Where(c => c.status == "Активен")
                .Select(c => new
                {
                    c.ContractsID,
                    c.start_date,
                    c.end_date,
                    c.monthly_rent,
                    Остаток_дней = DbFunctions.DiffDays(DateTime.Now, c.end_date)
                })
                .ToList();
            dgReport.ItemsSource = report;
        }

        private void ShowFinancialReport()
        {
            var report = _context.Properties1
                .Select(p => new
                {
                    p.address,
                    Доход = p.Contracts
                        .Where(c => c.status == "активен")
                        .SelectMany(c => c.Payments)
                        .Where(pay => pay.status == "оплачен")
                        .Sum(pay => (decimal?)pay.amount) ?? 0
                })
                .Select(x => new
                {
                    x.address,
                    x.Доход,
                })
                .ToList();
            dgReport.ItemsSource = report;
        }

        private void ShowOverduePaymentsReport()
        {
            var report = _context.Payments
                .Where(p => p.status == "просрочен")
                .Select(p => new
                {
                    p.Contracts.Tenants.name,
                    p.Contracts.Properties1.address,
                    p.amount,
                    p.payment_date
                })
                .ToList();
            dgReport.ItemsSource = report;
        }

        private void ShowPropertiesByStatusReport()
        {
            var statusItem = cmbStatus.SelectedItem as ComboBoxItem;
            if (statusItem == null) return;

            var status = statusItem.Content.ToString();
            var report = _context.Properties1
                .Where(p => p.status == status)
                .Select(p => new
                {
                    p.PropertiesID,
                    p.address,
                    p.type,
                    p.area,
                    p.rent_price,
                    p.owners.name
                })
                .ToList();
            dgReport.ItemsSource = report;
        }

        private IEnumerable<dynamic> CurrentReport { get; set; }
        private void ShowMonthlyStatisticsReport()
        {
            var report = _context.Payments
                .Where(p => !string.IsNullOrEmpty(p.month)) 
                .AsEnumerable() 
                .GroupBy(p => p.month) 
                .Select(g => new
        {
           Период = g.Key, 
           Количество_платежей = g.Count(),
           Общая_сумма = g.Sum(p => p.amount),
           Средний_платеж = g.Average(p => p.amount)
       })
       .OrderByDescending(x => x.Период) 
       .ToList();

            dgReport.ItemsSource = report;
            CurrentReport = report;
        }

        private void PrintButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentReport == null || !CurrentReport.Any())
            {
                MessageBox.Show("Нет данных для печати. Сначала сформируйте отчет.");
                return;
            }

            PrintService.PrintReport(CurrentReport, "Ежемесячная статистика платежей");
        }
        private void ExportToCsvButton_Click(object sender, RoutedEventArgs e)
        {
            CsvExportService.ExportToCsv(CurrentReport, "monthly_report");
        }
    }
}
